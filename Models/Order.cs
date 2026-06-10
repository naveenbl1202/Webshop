namespace WebShop.Models;

public class Order
{
    public int Id { get; set; }
    public string UserId { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Address { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
    public DateTime OrderDate { get; set; } = DateTime.Now;
    public decimal Total { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}