namespace OnMyWay.Service;

public interface IAddressService
{
    Task<List<AddressDto>> GetCustomerAddresses(int userId);
    Task<AddressDto> GetAddress(int id);
    Task<int> AddAddress(int userId, SaveAddressDto address);
    Task ChangeAddress(int id, SaveAddressDto address);
    Task DeleteAddress(int id);
}

public record AddressDto(
    string LocationName,
    string City,
    string Area,
    string Street,
    string BuildingNO,
    string Floor,
    string? Notes,
    int CoordinatesID
);
