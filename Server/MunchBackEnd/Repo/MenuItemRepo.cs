using Microsoft.EntityFrameworkCore;
using MunchBackEnd.Models;

public class MenuItemRepo : IMenuItemRepo
{
    private readonly MunchDbContext _context;

    public MenuItemRepo(MunchDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MenuItem>> GetAllMenuItemsAsync()
    {
        return await _context.MenuItems.ToListAsync();
    }

    public async Task<MenuItem?> GetMenuItemByIdAsync(Guid id)
    {
        return await _context.MenuItems.FindAsync(id);
    }

    public async Task<MenuItem> CreateMenuItemAsync(MenuItem menuItem)
    {
        _context.MenuItems.Add(menuItem);
        await _context.SaveChangesAsync();
        return menuItem;
    }

    public async Task<MenuItem?> UpdateMenuItemAsync(MenuItem menuItem)
    {
        var existingMenuItem = await _context.MenuItems.FindAsync(menuItem.Id);
        if (existingMenuItem == null)
        {
            return null;
        }

        existingMenuItem.Name = menuItem.Name;
        existingMenuItem.Description = menuItem.Description;
        existingMenuItem.Price = menuItem.Price;
        existingMenuItem.CategoryId = menuItem.CategoryId;

        await _context.SaveChangesAsync();
        return existingMenuItem;
    }

    public async Task<bool> DeleteMenuItemAsync(Guid id)
    {
        var menuItem = await _context.MenuItems.FindAsync(id);
        if (menuItem == null)
        {
            return false;
        }

        _context.MenuItems.Remove(menuItem);
        await _context.SaveChangesAsync();
        return true;
    }
}   