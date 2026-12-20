using AyoraStyleHub.Models;

namespace AyoraStyleHub.ViewModels;

public class OrdersViewModel
{
    public List<Order> Orders { get; set; } = [];

    public OrderStatus? Status { get; set; }
}

public class OrderDetailsViewModel
{
    public Order Order { get; set; } = null!;
}