using Microsoft.EntityFrameworkCore;
using MunchBackEnd.Models;

public class OrderItemRepo : IOrderItemRepo
{
    private readonly MunchDbContext _context;

    public OrderItemRepo(MunchDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderItem>> GetAllOrderItemsAsync()
    {
        return await _context.OrderItems.ToListAsync();
    }

    public async Task<OrderItem?> GetOrderItemByIdAsync(Guid id)
    {
        return await _context.OrderItems.FindAsync(id);
    }

    public async Task<OrderItem> CreateOrderItemAsync(OrderItem orderItem)
    {
        _context.OrderItems.Add(orderItem);
        await _context.SaveChangesAsync();
        return orderItem;
    }

    public async Task<OrderItem?> UpdateOrderItemAsync(OrderItem orderItem)
    {
        var existingOrderItem = await _context.OrderItems.FindAsync(orderItem.Id);
        if (existingOrderItem == null)
        {
            return null;
        }

        existingOrderItem.Quantity = orderItem.Quantity;
        existingOrderItem.UnitPrice = orderItem.UnitPrice;
        existingOrderItem.MenuItemId = orderItem.MenuItemId;
        existingOrderItem.OrderId = orderItem.OrderId;

        await _context.SaveChangesAsync();
        return existingOrderItem;
    }

    public async Task<bool> DeleteOrderItemAsync(Guid id)
    {
        var orderItem = await _context.OrderItems.FindAsync(id);
        if (orderItem == null)
        {
            return false;
        }

        _context.OrderItems.Remove(orderItem);
        await _context.SaveChangesAsync();
        return true;
    }
}