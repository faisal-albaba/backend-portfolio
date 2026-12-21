using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class StoresController : ControllerBase
{
    private readonly IStoreService _storeService;

    public StoresController(IStoreService storeService)
    {
        _storeService = storeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<StoreDto>>> GetStores()
    {
        return Ok(await _storeService.GetStores());
    }

    [HttpGet("SearchStores")]
    public async Task<ActionResult<PagedResultDto<StoreDto>>> SearchStores(string? name, [FromQuery] [Range(1, 100000)] int page = 1, [FromQuery] [AllowedValues(10, 20, 50)] int? pageSize = null)
    {
        var resolvedPageSize = pageSize ?? 20;
        var result = await _storeService.SearchStores(name, page, resolvedPageSize);
        return Ok(result);
    }

    [HttpGet("GetStoreDetails")]
    public async Task<ActionResult<StoreDetailsDto>> GetStoreDetails(int storeId)
    {
        var details = await _storeService.GetStoreDetails(storeId);
        return Ok(details);
    }

    [HttpGet("GetDashboard")]
    public async Task<ActionResult<StoreDashboardDto>> GetDashboard(int storeId)
    {
        var dashboard = await _storeService.GetDashboard(storeId);
        return Ok(dashboard);
    }

    [HttpGet("{storeId}/menu")]
    public async Task<ActionResult<List<MenuItemDto>>> GetMenu([FromRoute] int storeId)
    {
        return Ok(await _storeService.GetMenu(storeId));
    }

    [HttpGet("{storeId}/route")]
    public async Task<ActionResult<StoreRouteDto>> GetRoute([FromRoute] int storeId, [FromQuery] int addressId)
    {
        return Ok(await _storeService.GetRoute(storeId, addressId));
    }
}
