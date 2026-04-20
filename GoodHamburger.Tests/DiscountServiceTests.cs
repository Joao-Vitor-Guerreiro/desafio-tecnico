using GoodHamburger.Api.Models;
using GoodHamburger.Api.Services;
using Xunit;

namespace GoodHamburger.Tests;

public class DiscountServiceTests
{
    private readonly DiscountService _discountService;
    private readonly MenuService _menuService;

    public DiscountServiceTests()
    {
        _menuService = new MenuService();
        _discountService = new DiscountService(_menuService);
    }

    [Fact]
    public void CalculateDiscount_SandwichPotatoSoda_Returns20Percent()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XBurger, MenuItem.BatataFrita, MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0.20m, discount);
    }

    [Fact]
    public void CalculateDiscount_SandwichSoda_Returns15Percent()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XBurger, MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0.15m, discount);
    }

    [Fact]
    public void CalculateDiscount_SandwichPotato_Returns10Percent()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XBurger, MenuItem.BatataFrita };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0.10m, discount);
    }

    [Fact]
    public void CalculateDiscount_SandwichOnly_ReturnsNoDiscount()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XBurger };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0m, discount);
    }

    [Fact]
    public void CalculateDiscount_PotatoOnly_ReturnsNoDiscount()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.BatataFrita };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0m, discount);
    }

    [Fact]
    public void CalculateDiscount_SodaOnly_ReturnsNoDiscount()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0m, discount);
    }

    [Fact]
    public void CalculateDiscount_PotatoSodaOnly_ReturnsNoDiscount()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.BatataFrita, MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0m, discount);
    }

    [Fact]
    public void CalculateDiscount_XEggPotatoSoda_Returns20Percent()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XEgg, MenuItem.BatataFrita, MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0.20m, discount);
    }

    [Fact]
    public void CalculateDiscount_XBaconPotatoSoda_Returns20Percent()
    {
        // Preparar
        var items = new List<MenuItem> { MenuItem.XBacon, MenuItem.BatataFrita, MenuItem.Refrigerante };

        // Agir
        var discount = _discountService.CalculateDiscount(items);

        // Verificar
        Assert.Equal(0.20m, discount);
    }
}
