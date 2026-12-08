using Domain.Models;

namespace Domain.interfaces;

public interface IMenuItemRepository
{
    Task<(List<MenuItem> Items, int TotalCount)> GetAllMenuItems(
        int pageNumber, int pageSize, string? name, string? category,
        decimal? minPrice, decimal? maxPrice);
    Task<MenuItem> GetMenuItem(int id);
    Task<bool> AddMenuItem(MenuItem menuItem);
    Task<bool> UpdateMenuItem(MenuItem menuItem, int id);
    Task<bool> DeleteMenuItem(int id);
}
