using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface IAddressService
{
    Task<List<AddressDto>> GetCustomerAddresses(int userId);
    Task<AddressDto> GetAddress(int id);
    Task<int> AddAddress(int userId, SaveAddressDto address);
    Task ChangeAddress(int id, SaveAddressDto address);
    Task DeleteAddress(int id);
}
