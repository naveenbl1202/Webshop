using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebShop.Models;

namespace WebShop.Data;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "T-shirt", Description = "Skön bomullströja", Price = 199m, Category = "Kläder", ImageUrl = "https://picsum.photos/seed/tshirt/400/400" },
            new Product { Id = 2, Name = "Keps", Description = "Snygg keps", Price = 149m, Category = "Accessoarer", ImageUrl = "https://picsum.photos/seed/cap/400/400" },
            new Product { Id = 3, Name = "Sneakers", Description = "Bekväma skor", Price = 599m, Category = "Skor", ImageUrl = "https://picsum.photos/seed/sneakers/400/400" },
            new Product { Id = 100, Name = "Hoodie", Description = "Mjuk huvtröja", Price = 399m, Category = "Kläder", ImageUrl = "https://picsum.photos/seed/hoodie/400/400" },
            new Product { Id = 101, Name = "Jeans", Description = "Snygga jeans", Price = 499m, Category = "Kläder", ImageUrl = "https://picsum.photos/seed/jeans/400/400" },
            new Product { Id = 102, Name = "Solglasögon", Description = "UV-skyddade solglasögon", Price = 249m, Category = "Accessoarer", ImageUrl = "https://picsum.photos/seed/sunglasses/400/400" },
            new Product { Id = 103, Name = "Klocka", Description = "Elegant armbandsur", Price = 899m, Category = "Accessoarer", ImageUrl = "https://picsum.photos/seed/watch/400/400" },
            new Product { Id = 104, Name = "Ryggsäck", Description = "Rymlig ryggsäck", Price = 549m, Category = "Accessoarer", ImageUrl = "https://picsum.photos/seed/backpack/400/400" },
            new Product { Id = 105, Name = "Stövlar", Description = "Vattentäta stövlar", Price = 799m, Category = "Skor", ImageUrl = "https://picsum.photos/seed/boots/400/400" },
            new Product { Id = 106, Name = "Hörlurar", Description = "Trådlösa hörlurar", Price = 699m, Category = "Elektronik", ImageUrl = "https://picsum.photos/seed/headphones/400/400" },
            new Product { Id = 107, Name = "Powerbank", Description = "10000 mAh powerbank", Price = 299m, Category = "Elektronik", ImageUrl = "https://picsum.photos/seed/powerbank/400/400" },
            new Product { Id = 108, Name = "Bluetooth-högtalare", Description = "Bärbar högtalare", Price = 449m, Category = "Elektronik", ImageUrl = "https://picsum.photos/seed/speaker/400/400" }
        );
    }
}