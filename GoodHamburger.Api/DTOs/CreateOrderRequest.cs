using GoodHamburger.Api.Models;

namespace GoodHamburger.Api.DTOs;

public class CreateOrderRequest
{
    public List<MenuItem> Items { get; set; } = new();
}
