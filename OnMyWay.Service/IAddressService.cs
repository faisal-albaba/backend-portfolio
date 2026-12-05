namespace OnMyWay.Service;

public interface IAddressService
{
    Task<List<AddressDto>> GetCustomerAddresses(int userId);
    Task<AddressDto?> GetAddress(int id);
    Task<int> AddAddress(int userId, AddressDto address);
    Task ChangeAddress(int id, AddressDto address);
    Task DeleteAddress(int id);
}

public record AddressDto(
    string LocationName,
    string City,
    string Area,
    string Street,
    int BuildingNO,
    int Floor,
    string? Notes,
    int CoordinatesID
);
