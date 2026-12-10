using Domain.interfaces;
using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using System.Net;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class MenuItemService(IMenuItemRepository menuItemRepository, IMemoryCache memoryCache) : IMenuItemService
{
    private IMenuItemRepository _repository = menuItemRepository;
    private readonly IMemoryCache _cache = memoryCache;
    private int CacheVersion => _cache.GetOrCreate("MenuItems:Version", entry => 0);

    private void ClearCache()
    {
        _cache.Set("MenuItems:Version", CacheVersion + 1);
    }
    public async Task<ApiResponse<bool>> AddMenuItem(MenuItemDto menuItem)
    {
        var model = new MenuItem
        {
            MenuId = menuItem.MenuId,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            Category = menuItem.Category
        };
        var res = await _repository.AddMenuItem(model);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Added!" , true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError , "Not Added(" , false);
    }

    public async Task<ApiResponse<bool>> DeleteMenuItem(int id)
    {
        var res = await _repository.DeleteMenuItem(id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Deleted!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "MenuItem not found" , false);
    }

    public async Task<ApiResponse<PagedResult<MenuItemDto>>> GetAllMenuItems(MenuItemFilterDto filter)
    {
        return await _cache.GetOrCreateAsync<ApiResponse<PagedResult<MenuItemDto>>>($"MenuItems:{CacheVersion}:{filter.PageNumber}:{filter.PageSize}:{filter.Name}:{filter.Category}:{filter.MinPrice}:{filter.MaxPrice}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        // Защита от некорректных значений из query string.
        var pageNumber = filter.PageNumber < 1 ? 1 : filter.PageNumber;
        var pageSize = filter.PageSize < 1 ? 10 : filter.PageSize;
        pageSize = Math.Min(pageSize, 100);

        var (items, totalCount) = await _repository.GetAllMenuItems(
            pageNumber, pageSize, filter.Name, filter.Category,
            filter.MinPrice, filter.MaxPrice);

        var result = new PagedResult<MenuItemDto>
        {
            Items = items.Select(x => new MenuItemDto
            {
                MenuId = x.MenuId,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                Category = x.Category
            }).ToList(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return new ApiResponse<PagedResult<MenuItemDto>>(
            HttpStatusCode.OK, "List of menu items", result);
    
        });
    }

    public async Task<ApiResponse<MenuItemDto>> GetMenuItem(int id)
    {
        return await _cache.GetOrCreateAsync<ApiResponse<MenuItemDto>>($"MenuItems:{CacheVersion}:{id}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        var res = await _repository.GetMenuItem(id);
        return res != null
        ? new ApiResponse<MenuItemDto>(HttpStatusCode.OK , "MenuItem found" , new MenuItemDto
        {
            MenuId = res.MenuId,
            Name = res.Name,
            Description = res.Description,
            Price = res.Price,
            Category = res.Category
        })
        : new ApiResponse<MenuItemDto>(HttpStatusCode.NotFound , "MenuItem not found" , null);
    
        });
    }

    public async Task<ApiResponse<bool>> UpdateMenuItem(MenuItemDto menuItem , int id)
    {
        var model = new MenuItem
        {
            MenuId = menuItem.MenuId,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            Category = menuItem.Category
        };
        var res = await _repository.UpdateMenuItem(model , id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Updated!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "MenuItem not found" , false);
    }
}
