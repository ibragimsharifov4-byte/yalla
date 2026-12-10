using Domain.interfaces;
using Application.DTOs;
using Application.interfaces;
using Application.Responses;
using Domain.Models;
using System.Net;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class OrderService(IOrderRepository orderRepository, IMemoryCache memoryCache) : IOrderService
{
    private IOrderRepository _repository = orderRepository;
    private readonly IMemoryCache _cache = memoryCache;
    private int CacheVersion => _cache.GetOrCreate("Orders:Version", entry => 0);

    private void ClearCache()
    {
        _cache.Set("Orders:Version", CacheVersion + 1);
    }
    public async Task<ApiResponse<bool>> AddOrder(OrderDto order)
    {
        var model = new Order
        {
            CompanyId = order.CompanyId,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount
        };
        var res = await _repository.AddOrder(model);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Added!" , true)
        : new ApiResponse<bool>(HttpStatusCode.InternalServerError , "Not Added(" , false);
    }

    public async Task<ApiResponse<bool>> DeleteOrder(int id)
    {
        var res = await _repository.DeleteOrder(id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Deleted!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "Order not found" , false);
    }

    public async Task<ApiResponse<List<OrderDto>>> GetAllOrders()
    {
        return await _cache.GetOrCreateAsync<ApiResponse<List<OrderDto>>>($"Orders:{CacheVersion}:All", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        var res = await _repository.GetAllOrders();
        var list = res.Select(x => new OrderDto
        {
            CompanyId = x.CompanyId,
            OrderDate = x.OrderDate,
            Status = x.Status,
            TotalAmount = x.TotalAmount
        }).ToList();
        return new ApiResponse<List<OrderDto>>(HttpStatusCode.OK , "List of orders" , list);
    
        });
    }

    public async Task<ApiResponse<OrderDto>> GetOrder(int id)
    {
        return await _cache.GetOrCreateAsync<ApiResponse<OrderDto>>($"Orders:{CacheVersion}:{id}", async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
        var res = await _repository.GetOrder(id);
        return res != null
        ? new ApiResponse<OrderDto>(HttpStatusCode.OK , "Order found" , new OrderDto
        {
            CompanyId = res.CompanyId,
            OrderDate = res.OrderDate,
            Status = res.Status,
            TotalAmount = res.TotalAmount
        })
        : new ApiResponse<OrderDto>(HttpStatusCode.NotFound , "Order not found" , null);
    
        });
    }

    public async Task<ApiResponse<bool>> UpdateOrder(OrderDto order , int id)
    {
        var model = new Order
        {
            CompanyId = order.CompanyId,
            OrderDate = order.OrderDate,
            Status = order.Status,
            TotalAmount = order.TotalAmount
        };
        var res = await _repository.UpdateOrder(model , id);
        if (res)
            ClearCache();
        return res
        ? new ApiResponse<bool>(HttpStatusCode.OK , "Updated!" , true)
        : new ApiResponse<bool>(HttpStatusCode.NotFound , "Order not found" , false);
    }
}
