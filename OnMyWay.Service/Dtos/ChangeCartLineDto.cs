using System.ComponentModel.DataAnnotations;

namespace OnMyWay.Service.Dtos;

public class ChangeCartLineDto
{
    [Range(1, 20)]
    public int Quantity { get; set; }
}
