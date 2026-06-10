using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebShop.Data;
using WebShop.Models;

namespace WebShop.Controllers;

[Authorize]
public class AdminController : Controller
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index() => View(await _context.Products.ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        FixOptionalFields(product);
        if (!ModelState.IsValid) return View(product);
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Product product)
    {
        FixOptionalFields(product);
        if (!ModelState.IsValid) return View(product);
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product != null)
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction("Index");
    }

    private void FixOptionalFields(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Description)) { product.Description = ""; ModelState.Remove(nameof(Product.Description)); }
        if (string.IsNullOrWhiteSpace(product.Category)) { product.Category = "Övrigt"; ModelState.Remove(nameof(Product.Category)); }
        if (string.IsNullOrWhiteSpace(product.ImageUrl))
        {
            var text = string.IsNullOrWhiteSpace(product.Name) ? "Produkt" : product.Name;
            product.ImageUrl = "https://placehold.co/200x200?text=" + Uri.EscapeDataString(text);
            ModelState.Remove(nameof(Product.ImageUrl));
        }
    }
}