using Microsoft.AspNetCore.Mvc;
using OnMyWay.Service;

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
    public Task<List<StoreDto>> GetStores()
    {
        return _storeService.GetStores();
    }

    [HttpGet("{storeId}/menu")]
    public Task<List<MenuItemDto>> GetMenu([FromRoute] int storeId)
    {
        return _storeService.GetMenu(storeId);
    }
}
