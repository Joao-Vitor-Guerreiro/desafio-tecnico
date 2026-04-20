using GoodHamburger.Client.Models;
using System.Net.Http.Json;
using System.Text.Json;

namespace GoodHamburger.Client.Services;

public class OrderService
{
    private readonly HttpClient _httpClient;

    public OrderService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MenuInfo>> GetMenuAsync()
    {
        try
        {
            var menu = await _httpClient.GetFromJsonAsync<List<MenuInfo>>("api/menu");
            return menu ?? new List<MenuInfo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar cardápio: {ex.Message}");
            return new List<MenuInfo>();
        }
    }

    public async Task<List<Order>> GetOrdersAsync()
    {
        try
        {
            var orders = await _httpClient.GetFromJsonAsync<List<Order>>("api/orders");
            return orders ?? new List<Order>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar pedidos: {ex.Message}");
            return new List<Order>();
        }
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        try
        {
            var order = await _httpClient.GetFromJsonAsync<Order>($"api/orders/{id}");
            return order;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao buscar pedido: {ex.Message}");
            return null;
        }
    }

    public async Task<Order?> CreateOrderAsync(CreateOrderRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/orders", request);
            if (response.IsSuccessStatusCode)
            {
                var order = await response.Content.ReadFromJsonAsync<Order>();
                return order;
            }
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ao criar pedido: {error}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao criar pedido: {ex.Message}");
            return null;
        }
    }

    public async Task<Order?> UpdateOrderAsync(int id, CreateOrderRequest request)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/orders/{id}", request);
            if (response.IsSuccessStatusCode)
            {
                var order = await response.Content.ReadFromJsonAsync<Order>();
                return order;
            }
            var error = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ao atualizar pedido: {error}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao atualizar pedido: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> DeleteOrderAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/orders/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao deletar pedido: {ex.Message}");
            return false;
        }
    }
}
