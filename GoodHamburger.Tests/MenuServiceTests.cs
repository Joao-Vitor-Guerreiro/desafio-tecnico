using GoodHamburger.Api.Models;
using GoodHamburger.Api.Services;
using Xunit;

namespace GoodHamburger.Tests;

public class MenuServiceTests
{
    private readonly MenuService _menuService;

    public MenuServiceTests()
    {
        _menuService = new MenuService();
    }

    [Fact]
    public void GetMenu_ReturnsAllItems()
    {
        // Agir
        var menu = _menuService.GetMenu();

        // Verificar
        Assert.Equal(5, menu.Count);
        Assert.Contains(menu, m => m.Item == MenuItem.XBurger);
        Assert.Contains(menu, m => m.Item == MenuItem.XEgg);
        Assert.Contains(menu, m => m.Item == MenuItem.XBacon);
        Assert.Contains(menu, m => m.Item == MenuItem.BatataFrita);
        Assert.Contains(menu, m => m.Item == MenuItem.Refrigerante);
    }

    [Fact]
    public void GetPrice_XBurger_ReturnsCorrectPrice()
    {
        // Agir
        var price = _menuService.GetPrice(MenuItem.XBurger);

        // Verificar
        Assert.Equal(5.00m, price);
    }

    [Fact]
    public void GetPrice_XEgg_ReturnsCorrectPrice()
    {
        // Agir
        var price = _menuService.GetPrice(MenuItem.XEgg);

        // Verificar
        Assert.Equal(4.50m, price);
    }

    [Fact]
    public void GetPrice_XBacon_ReturnsCorrectPrice()
    {
        // Agir
        var price = _menuService.GetPrice(MenuItem.XBacon);

        // Verificar
        Assert.Equal(7.00m, price);
    }

    [Fact]
    public void GetPrice_BatataFrita_ReturnsCorrectPrice()
    {
        // Agir
        var price = _menuService.GetPrice(MenuItem.BatataFrita);

        // Verificar
        Assert.Equal(2.00m, price);
    }

    [Fact]
    public void GetPrice_Refrigerante_ReturnsCorrectPrice()
    {
        // Agir
        var price = _menuService.GetPrice(MenuItem.Refrigerante);

        // Verificar
        Assert.Equal(2.50m, price);
    }

    [Fact]
    public void IsSandwich_XBurger_ReturnsTrue()
    {
        // Agir
        var isSandwich = _menuService.IsSandwich(MenuItem.XBurger);

        // Verificar
        Assert.True(isSandwich);
    }

    [Fact]
    public void IsSandwich_XEgg_ReturnsTrue()
    {
        // Agir
        var isSandwich = _menuService.IsSandwich(MenuItem.XEgg);

        // Verificar
        Assert.True(isSandwich);
    }

    [Fact]
    public void IsSandwich_XBacon_ReturnsTrue()
    {
        // Agir
        var isSandwich = _menuService.IsSandwich(MenuItem.XBacon);

        // Verificar
        Assert.True(isSandwich);
    }

    [Fact]
    public void IsSandwich_BatataFrita_ReturnsFalse()
    {
        // Agir
        var isSandwich = _menuService.IsSandwich(MenuItem.BatataFrita);

        // Verificar
        Assert.False(isSandwich);
    }

    [Fact]
    public void IsSandwich_Refrigerante_ReturnsFalse()
    {
        // Agir
        var isSandwich = _menuService.IsSandwich(MenuItem.Refrigerante);

        // Verificar
        Assert.False(isSandwich);
    }

    [Fact]
    public void IsSide_BatataFrita_ReturnsTrue()
    {
        // Agir
        var isSide = _menuService.IsSide(MenuItem.BatataFrita);

        // Verificar
        Assert.True(isSide);
    }

    [Fact]
    public void IsSide_Refrigerante_ReturnsTrue()
    {
        // Agir
        var isSide = _menuService.IsSide(MenuItem.Refrigerante);

        // Verificar
        Assert.True(isSide);
    }

    [Fact]
    public void IsSide_XBurger_ReturnsFalse()
    {
        // Agir
        var isSide = _menuService.IsSide(MenuItem.XBurger);

        // Verificar
        Assert.False(isSide);
    }
}
