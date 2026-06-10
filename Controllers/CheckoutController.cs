using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;
using WebShop.Models;
using WebShop.Services;

namespace WebShop.Controllers;

[Authorize]
public class CheckoutController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly EmailService _emailService;
    private const string CartKey = "Cart";

    public CheckoutController(AppDbContext context, UserManager<IdentityUser> userManager, EmailService emailService)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
    }

    private List<CartItem> GetCart() =>
        HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

    public IActionResult Index()
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction("Index", "Cart");
        return View(cart);
    }

    [HttpPost]
    public IActionResult Payment(string customerName, string address, string paymentMethod)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction("Index", "Cart");

        ViewBag.CustomerName = customerName;
        ViewBag.Address = address;
        ViewBag.PaymentMethod = paymentMethod;
        ViewBag.Total = cart.Sum(i => i.Price * i.Quantity);
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder(string customerName, string address, string paymentMethod)
    {
        var cart = GetCart();
        if (!cart.Any()) return RedirectToAction("Index", "Cart");

        var order = new Order
        {
            UserId = _userManager.GetUserId(User) ?? "",
            CustomerName = customerName,
            Address = address,
            PaymentMethod = paymentMethod,
            OrderDate = DateTime.Now,
            Total = cart.Sum(i => i.Price * i.Quantity),
            Items = cart.Select(i => new OrderItem { ProductName = i.Name, Price = i.Price, Quantity = i.Quantity }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        HttpContext.Session.Remove(CartKey);

        // Skicka orderbekräftelse via e-post (kraschar inte kassan om det misslyckas)
        var userEmail = User.Identity?.Name;
        if (!string.IsNullOrEmpty(userEmail))
        {
            try
            {
                var rows = string.Join("", order.Items.Select(i => $"<li>{i.ProductName} × {i.Quantity} – {i.Price * i.Quantity} kr</li>"));
                var body = $@"<h2>Tack för din beställning, {customerName}!</h2>
                    <p>Ordernummer: <strong>#{order.Id}</strong></p>
                    <ul>{rows}</ul>
                    <p><strong>Totalt: {order.Total} kr</strong></p>
                    <p>Betalsätt: {order.PaymentMethod}</p>
                    <p>Leveransadress: {order.Address}</p>";
                await _emailService.SendAsync(userEmail, $"Orderbekräftelse #{order.Id} – WebShop", body);
            }
            catch { /* loggas tyst – e-postfel ska inte stoppa köpet */ }
        }

        return RedirectToAction("Confirmation", new { id = order.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var order = await _context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        return View(order);
    }

    public async Task<IActionResult> MyOrders()
    {
        var userId = _userManager.GetUserId(User);
        var orders = await _context.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Items)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
        return View(orders);
    }
}