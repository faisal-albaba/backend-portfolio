using OnMyWay.Service.Dtos;

namespace OnMyWay.Service;

public interface ICustomerService
{
    Task<int> AddCustomer(SaveCustomerDto dto);
    Task<CustomerDto> GetCustomer(int customerId);
    Task ChangeCustomer(int customerId, SaveCustomerDto dto);
}
