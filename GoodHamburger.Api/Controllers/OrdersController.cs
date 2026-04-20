using GoodHamburger.Api.DTOs;
using GoodHamburger.Api.Extensions;
using GoodHamburger.Api.Models;
using GoodHamburger.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoodHamburger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderRepository _orderRepository;
    private readonly MenuService _menuService;
    private readonly DiscountService _discountService;

    public OrdersController(OrderRepository orderRepository, MenuService menuService, DiscountService discountService)
    {
        _orderRepository = orderRepository;
        _menuService = menuService;
        _discountService = discountService;
    }

    [HttpGet]
    public ActionResult<List<OrderResponse>> GetOrders()
    {
        var orders = _orderRepository.GetAll();
        var response = orders.MapToResponse(_menuService);
        return Ok(response);
    }

    [HttpGet("{id}")]
    public ActionResult<OrderResponse> GetOrder(int id)
    {
        var order = _orderRepository.GetById(id);
        if (order == null)
        {
            return NotFound(new ErrorResponse { Message = "Pedido não encontrado" });
        }
        return Ok(order.MapToResponse(_menuService));
    }

    [HttpPost]
    public ActionResult<OrderResponse> CreateOrder([FromBody] CreateOrderRequest request)
    {
        // Valida itens
        if (request.Items == null || request.Items.Count == 0)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido deve conter pelo menos um item" });
        }

        // Verifica itens duplicados
        var duplicates = request.Items
            .GroupBy(i => i)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Any())
        {
            var duplicateNames = string.Join(", ", duplicates.Select(d => _menuService.GetMenuItem(d)?.Name ?? d.ToString()));
            return BadRequest(new ErrorResponse { Message = $"Itens duplicados não permitidos: {duplicateNames}" });
        }

        // Valida apenas um sanduíche, uma batata e um refrigerante
        var sandwichCount = request.Items.Count(i => _menuService.IsSandwich(i));
        var potatoCount = request.Items.Count(i => i == MenuItem.BatataFrita);
        var sodaCount = request.Items.Count(i => i == MenuItem.Refrigerante);

        if (sandwichCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas um sanduíche" });
        }
        if (potatoCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas uma batata frita" });
        }
        if (sodaCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas um refrigerante" });
        }

        // Cria itens do pedido com preços
        var orderItems = request.Items.Select(item => new OrderItem
        {
            Item = item,
            Price = _menuService.GetPrice(item)
        }).ToList();

        // Calcula totais
        var subtotal = orderItems.Sum(i => i.Price);
        var discountRate = _discountService.CalculateDiscount(request.Items);
        var discount = subtotal * discountRate;
        var total = subtotal - discount;

        var order = new Order
        {
            Items = orderItems,
            Subtotal = subtotal,
            Discount = discount,
            Total = total
        };

        var createdOrder = _orderRepository.Add(order);
        return CreatedAtAction(nameof(GetOrder), new { id = createdOrder.Id }, createdOrder.MapToResponse(_menuService));
    }

    [HttpPut("{id}")]
    public ActionResult<OrderResponse> UpdateOrder(int id, [FromBody] CreateOrderRequest request)
    {
        var existingOrder = _orderRepository.GetById(id);
        if (existingOrder == null)
        {
            return NotFound(new ErrorResponse { Message = "Pedido não encontrado" });
        }

        // Valida itens
        if (request.Items == null || request.Items.Count == 0)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido deve conter pelo menos um item" });
        }

        // Verifica itens duplicados
        var duplicates = request.Items
            .GroupBy(i => i)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicates.Any())
        {
            var duplicateNames = string.Join(", ", duplicates.Select(d => _menuService.GetMenuItem(d)?.Name ?? d.ToString()));
            return BadRequest(new ErrorResponse { Message = $"Itens duplicados não permitidos: {duplicateNames}" });
        }

        // Valida apenas um sanduíche, uma batata e um refrigerante
        var sandwichCount = request.Items.Count(i => _menuService.IsSandwich(i));
        var potatoCount = request.Items.Count(i => i == MenuItem.BatataFrita);
        var sodaCount = request.Items.Count(i => i == MenuItem.Refrigerante);

        if (sandwichCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas um sanduíche" });
        }
        if (potatoCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas uma batata frita" });
        }
        if (sodaCount > 1)
        {
            return BadRequest(new ErrorResponse { Message = "O pedido pode conter apenas um refrigerante" });
        }

        // Cria itens do pedido com preços
        var orderItems = request.Items.Select(item => new OrderItem
        {
            Item = item,
            Price = _menuService.GetPrice(item)
        }).ToList();

        // Calcula totais
        var subtotal = orderItems.Sum(i => i.Price);
        var discountRate = _discountService.CalculateDiscount(request.Items);
        var discount = subtotal * discountRate;
        var total = subtotal - discount;

        existingOrder.Items = orderItems;
        existingOrder.Subtotal = subtotal;
        existingOrder.Discount = discount;
        existingOrder.Total = total;

        var updatedOrder = _orderRepository.Update(id, existingOrder);
        if (updatedOrder == null)
        {
            return NotFound(new ErrorResponse { Message = "Pedido não encontrado" });
        }
        return Ok(updatedOrder.MapToResponse(_menuService));
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteOrder(int id)
    {
        var existingOrder = _orderRepository.GetById(id);
        if (existingOrder == null)
        {
            return NotFound(new ErrorResponse { Message = "Pedido não encontrado" });
        }

        _orderRepository.Delete(id);
        return NoContent();
    }
}
