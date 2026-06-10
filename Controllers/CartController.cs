using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;
using WebShop.Models;

namespace WebShop.Controllers;

public class CartController : Controller
{
    private readonly AppDbContext _context;
    private const string CartKey = "Cart";

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    private List<CartItem> GetCart() =>
        HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();

    private void SaveCart(List<CartItem> cart) =>
        HttpContext.Session.SetObject(CartKey, cart);

    public IActionResult Index() => View(GetCart());

    [HttpPost]
    public async Task<IActionResult> Add(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();

        var cart = GetCart();
        var item = cart.FirstOrDefault(c => c.ProductId == id);
        if (item == null)
            cart.Add(new CartItem { ProductId = product.Id, Name = product.Name, Price = product.Price, Quantity = 1 });
        else
            item.Quantity++;

        SaveCart(cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remove(int id)
    {
        var cart = GetCart();
        cart.RemoveAll(c => c.ProductId == id);
        SaveCart(cart);
        return RedirectToAction("Index");
    }
}