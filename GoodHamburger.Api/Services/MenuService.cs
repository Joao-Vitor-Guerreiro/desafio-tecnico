using GoodHamburger.Api.Models;

namespace GoodHamburger.Api.Services;

public class MenuService
{
    private static readonly Dictionary<MenuItem, MenuInfo> _menu = new()
    {
        { MenuItem.XBurger, new MenuInfo { Item = MenuItem.XBurger, Name = "X Burger", Price = 5.00m, Category = "Sanduíche" } },
        { MenuItem.XEgg, new MenuInfo { Item = MenuItem.XEgg, Name = "X Egg", Price = 4.50m, Category = "Sanduíche" } },
        { MenuItem.XBacon, new MenuInfo { Item = MenuItem.XBacon, Name = "X Bacon", Price = 7.00m, Category = "Sanduíche" } },
        { MenuItem.BatataFrita, new MenuInfo { Item = MenuItem.BatataFrita, Name = "Batata frita", Price = 2.00m, Category = "Acompanhamento" } },
        { MenuItem.Refrigerante, new MenuInfo { Item = MenuItem.Refrigerante, Name = "Refrigerante", Price = 2.50m, Category = "Acompanhamento" } }
    };

    public List<MenuInfo> GetMenu()
    {
        return _menu.Values.OrderBy(m => m.Item).ToList();
    }

    public MenuInfo? GetMenuItem(MenuItem item)
    {
        return _menu.TryGetValue(item, out var menuInfo) ? menuInfo : null;
    }

    public decimal GetPrice(MenuItem item)
    {
        return _menu[item].Price;
    }

    public bool IsSandwich(MenuItem item)
    {
        return item is MenuItem.XBurger or MenuItem.XEgg or MenuItem.XBacon;
    }

    public bool IsSide(MenuItem item)
    {
        return item is MenuItem.BatataFrita or MenuItem.Refrigerante;
    }
}
