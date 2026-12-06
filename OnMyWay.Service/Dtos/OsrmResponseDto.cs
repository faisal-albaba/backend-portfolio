using System.Collections.Generic;

namespace OnMyWay.Service.Dtos;

public class OsrmResponseDto
{
    public string Code { get; set; } = string.Empty;
    public List<OsrmRouteDto> Routes { get; set; } = new List<OsrmRouteDto>();
}
