using GoodHamburger.Api.Models;

namespace GoodHamburger.Api.Services;

public class OrderRepository
{
    private readonly Dictionary<int, Order> _orders = new();
    private int _nextId = 1;

    public Order? GetById(int id)
    {
        return _orders.TryGetValue(id, out var order) ? order : null;
    }

    public List<Order> GetAll()
    {
        return _orders.Values.OrderByDescending(o => o.CreatedAt).ToList();
    }

    public Order Add(Order order)
    {
        order.Id = _nextId++;
        order.CreatedAt = DateTime.Now;
        _orders[order.Id] = order;
        return order;
    }

    public Order? Update(int id, Order order)
    {
        if (!_orders.ContainsKey(id))
            return null;

        order.Id = id;
        order.UpdatedAt = DateTime.Now;
        _orders[id] = order;
        return order;
    }

    public bool Delete(int id)
    {
        return _orders.Remove(id);
    }
}
