using System.Globalization;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using OnMyWay.Service.Dtos;
using OnMyWay.Service.Options;

namespace OnMyWay.Service;

public class RouteClient : IRouteClient
{
    private readonly HttpClient _httpClient;

    public RouteClient(HttpClient httpClient, IOptions<RouteServiceOptions> routeServiceOptions)
    {
        var options = routeServiceOptions.Value;

        httpClient.BaseAddress = new Uri(options.BaseAddress);
        httpClient.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("YourApp/1.0 (a learning project)");

        _httpClient = httpClient;
    }

    public async Task<OsrmResponseDto?> GetRoute(PinDto fromPin, PinDto toPin)
    {
        var url = $"route/v1/driving/{fromPin.Longitude.ToString(CultureInfo.InvariantCulture)},{fromPin.Latitude.ToString(CultureInfo.InvariantCulture)};" +
                  $"{toPin.Longitude.ToString(CultureInfo.InvariantCulture)},{toPin.Latitude.ToString(CultureInfo.InvariantCulture)}?overview=false";

        return await _httpClient.GetFromJsonAsync<OsrmResponseDto>(url);
    }
}
