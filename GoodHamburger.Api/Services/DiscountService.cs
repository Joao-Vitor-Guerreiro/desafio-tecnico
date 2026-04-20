using GoodHamburger.Api.Models;

namespace GoodHamburger.Api.Services;

public class DiscountService
{
    private readonly MenuService _menuService;

    public DiscountService(MenuService menuService)
    {
        _menuService = menuService;
    }

    public decimal CalculateDiscount(List<MenuItem> items)
    {
        bool hasSandwich = items.Any(i => _menuService.IsSandwich(i));
        bool hasPotato = items.Contains(MenuItem.BatataFrita);
        bool hasSoda = items.Contains(MenuItem.Refrigerante);

        if (hasSandwich && hasPotato && hasSoda)
        {
            return 0.20m; // 20% de desconto
        }
        else if (hasSandwich && hasSoda)
        {
            return 0.15m; // 15% de desconto
        }
        else if (hasSandwich && hasPotato)
        {
            return 0.10m; // 10% de desconto
        }

        return 0m;
    }
}
