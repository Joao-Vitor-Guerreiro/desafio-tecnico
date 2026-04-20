using GoodHamburger.Api.Models;

namespace GoodHamburger.Api.DTOs;

public class OrderResponse
{
    public int Id { get; set; }
    public List<OrderItemResponse> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class OrderItemResponse
{
    public MenuItem Item { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
