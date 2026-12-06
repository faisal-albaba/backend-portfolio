using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IRouteClient
{
    Task<OsrmResponseDto?> GetRoute(PinDto fromPin, PinDto toPin);
}
