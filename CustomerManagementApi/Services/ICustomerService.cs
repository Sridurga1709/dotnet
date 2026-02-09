public interface ICustomerService {
    IEnumerable<CustomerResponseDto> GetAllCustomers();
    CustomerResponseDto GetCustomerById(int id);
    CustomerResponseDto CreateCustomer(CreateCustomerDTO customerDto);
    void UpdateCustomer(int id, CreateCustomerDTO customerDto);
}