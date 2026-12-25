using MunchBackEnd.Models;
public interface IOrderItemRepo
{
    Task<IEnumerable<OrderItem>> GetAllOrderItemsAsync();
    Task<OrderItem?> GetOrderItemByIdAsync(Guid id);
    Task<OrderItem> CreateOrderItemAsync(OrderItem orderItem);
    Task<OrderItem?> UpdateOrderItemAsync(OrderItem orderItem);
    Task<bool> DeleteOrderItemAsync(Guid id);
}