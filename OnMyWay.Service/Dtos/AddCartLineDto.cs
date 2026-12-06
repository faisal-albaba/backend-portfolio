using System.ComponentModel.DataAnnotations;

namespace OnMyWay.Service.Dtos;

public class AddCartLineDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 20)]
    public int Quantity { get; set; }

    public List<int> OptionIds { get; set; } = new List<int>();

    [MaxLength(200)]
    public string? Note { get; set; }
}
