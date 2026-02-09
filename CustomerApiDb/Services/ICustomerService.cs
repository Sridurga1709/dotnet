using CustomerApiDb.DTOs;

namespace CustomerApiDb.Services;

public interface ICustomerService
{
    Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync();
    Task<CustomerResponseDto?> GetCustomerByIdAsync(int id);
    Task<CustomerResponseDto> CreateCustomerAsync(CreateCustomerDto customerDto);
    Task<bool> UpdateCustomerAsync(int id, CreateCustomerDto customerDto);
    Task<bool> DeleteCustomerAsync(int id);
}
