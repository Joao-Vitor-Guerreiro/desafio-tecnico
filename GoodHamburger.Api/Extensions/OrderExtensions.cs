using GoodHamburger.Api.DTOs;
using GoodHamburger.Api.Models;
using GoodHamburger.Api.Services;

namespace GoodHamburger.Api.Extensions;

public static class OrderExtensions
{
    public static OrderResponse MapToResponse(this Order order, MenuService menuService)
    {
        return new OrderResponse
        {
            Id = order.Id,
            Items = order.Items.Select(item => new OrderItemResponse
            {
                Item = item.Item,
                Name = menuService.GetMenuItem(item.Item)?.Name ?? item.Item.ToString(),
                Price = item.Price
            }).ToList(),
            Subtotal = order.Subtotal,
            Discount = order.Discount,
            Total = order.Total,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt
        };
    }

    public static List<OrderResponse> MapToResponse(this List<Order> orders, MenuService menuService)
    {
        return orders.Select(order => order.MapToResponse(menuService)).ToList();
    }
}
