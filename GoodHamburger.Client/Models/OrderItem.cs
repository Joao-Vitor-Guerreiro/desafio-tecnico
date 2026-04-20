namespace GoodHamburger.Client.Models;

public class OrderItem
{
    public MenuItem Item { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
