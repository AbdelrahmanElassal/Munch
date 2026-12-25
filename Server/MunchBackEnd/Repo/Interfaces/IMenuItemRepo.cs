using MunchBackEnd.Models;
public interface IMenuItemRepo
{
    Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync();
    Task<MenuItem?> GetMenuItemByIdAsync(Guid id);
    Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem);
    Task<MenuItem?> UpdateMenuItemAsync(MenuItem menuItem);
    Task<bool> DeleteMenuItemAsync(Guid id);
}