using System.Threading.Tasks;
using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface ICartService
{
    Task<CartDto?> GetCart(int customerId);
    Task AddLine(int customerId, AddCartLineDto dto);
    Task ChangeQuantity(int cartLineId, ChangeCartLineDto dto);
    Task RemoveLine(int cartLineId);
    Task EmptyCart(int customerId);
}
