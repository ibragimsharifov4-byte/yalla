using Domain.interfaces;
using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using System.Net;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class MenuService(IMenuRepository menuRepository, IMemoryCache memoryCache) : IMenuService
{
    private IMenuRepository _repository = menuRepository;
    private readonly IMemoryCache _cache = memoryCache;
    private int CacheVersion => _cache.GetOrCreate("Menus:Version", entry => 0);

    private void ClearCache()
    {
        _cache.Set("Menus:Version", CacheVersion + 1);
    }
    public async Task<ApiResponse<bool>> AddMenu(MenuDto menu)
    {
        var model = new Menu
        {
            MenuDate = menu.MenuDate,
            IsActive = menu.IsActive
        };
        var res = await _repository.AddMenu(model);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Added!" , true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError , "Not Added(" , false);
    }

    public async Task<ApiResponse<bool>> DeleteMenu(int id)
    {
        var res = await _repository.DeleteMenu(id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Deleted!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "Menu not found" , false);
    }

    public async Task<ApiResponse<List<MenuDto>>> GetAllMenus()
    {
        return await _cache.GetOrCreateAsync<ApiResponse<List<MenuDto>>>($"Menus:{CacheVersion}:All", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        var res = await _repository.GetAllMenus();
        var list = res.Select(x => new MenuDto
        {
            MenuDate = x.MenuDate,
            IsActive = x.IsActive
        }).ToList();
        return new ApiResponse<List<MenuDto>>(HttpStatusCode.OK , "List of menus" , list);
    
        });
    }

    public async Task<ApiResponse<MenuDto>> GetMenu(int id)
    {
        return await _cache.GetOrCreateAsync<ApiResponse<MenuDto>>($"Menus:{CacheVersion}:{id}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        var res = await _repository.GetMenu(id);
        return res != null
        ? new ApiResponse<MenuDto>(HttpStatusCode.OK , "Menu found" , new MenuDto
        {
            MenuDate = res.MenuDate,
            IsActive = res.IsActive
        })
        : new ApiResponse<MenuDto>(HttpStatusCode.NotFound , "Menu not found" , null);
    
        });
    }

    public async Task<ApiResponse<bool>> UpdateMenu(MenuDto menu , int id)
    {
        var model = new Menu
        {
            MenuDate = menu.MenuDate,
            IsActive = menu.IsActive
        };
        var res = await _repository.UpdateMenu(model , id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Updated!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "Menu not found" , false);
    }
}
