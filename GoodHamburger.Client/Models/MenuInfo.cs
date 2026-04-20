namespace GoodHamburger.Client.Models;

public class MenuInfo
{
    public MenuItem Item { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
}
