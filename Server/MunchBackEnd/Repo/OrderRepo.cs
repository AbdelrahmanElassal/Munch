using Microsoft.EntityFrameworkCore;
using MunchBackEnd.Models;

public class OrderRepo : IOrderRepo
{
    private readonly MunchDbContext _context;

    public OrderRepo(MunchDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _context.Orders.ToListAsync();
    }

    public async Task<Order?> GetOrderByIdAsync(Guid id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<Order> CreateOrderAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> UpdateOrderAsync(Order order)
    {
        var existingOrder = await _context.Orders.FindAsync(order.Id);
        if (existingOrder == null)
        {
            return null;
        }

        existingOrder.UserId = order.UserId;
        existingOrder.CreatedAt = order.CreatedAt;
        existingOrder.Status = order.Status;

        await _context.SaveChangesAsync();
        return existingOrder;
    }

    public async Task<bool> DeleteOrderAsync(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return false;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
        return true;
    }


    public async Task<IEnumerable<Order>> GetOrdersByUserIdAsync(Guid id)
    {
        return await _context.Orders.AsNoTracking().Where(o => o.UserId == id).ToListAsync();
    }
}