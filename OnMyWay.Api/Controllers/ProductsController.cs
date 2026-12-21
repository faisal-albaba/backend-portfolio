using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using OnMyWay.Service;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Api.Controllers;

[ApiController]
[Route("v1/Products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet("SearchProducts")]
    public async Task<ActionResult<PagedResultDto<ProductSearchItemDto>>> SearchProducts(
        [FromQuery] int? storeId,
        [FromQuery] string? text,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        [FromQuery] bool? inStockOnly,
        [FromQuery] [AllowedValues("name", "price")] string? sortBy = "name",
        [FromQuery] bool? descending = false,
        [FromQuery] [Range(1, 100000)] int page = 1,
        [FromQuery] [AllowedValues(10, 20, 50)] int? pageSize = null)
    {
        var resolvedPageSize = pageSize ?? 20;
        var result = await _productService.SearchProducts(
            storeId, text, minPrice, maxPrice, inStockOnly, sortBy, descending, page, resolvedPageSize);
        return Ok(result);
    }
}
