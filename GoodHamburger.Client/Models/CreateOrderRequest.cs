namespace GoodHamburger.Client.Models;

public class CreateOrderRequest
{
    public List<MenuItem> Items { get; set; } = new();
}
