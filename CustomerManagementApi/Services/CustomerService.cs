public class CustomerService : ICustomerService
{
    private readonly List<Customer> _customers = new();
    private int _nextId = 1;

    public IEnumerable<CustomerResponseDto> GetAllCustomers()
    {
        Console.WriteLine($"Fetching all customers: {_customers.Count}");
        return _customers.Select(c => new CustomerResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Email = c.Email
        });
    }

    public CustomerResponseDto GetCustomerById(int id)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) return null;

        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }

    public CustomerResponseDto CreateCustomer(CreateCustomerDTO customerDto)
    {
        var customer = new Customer
        {
            Id = _nextId++,
            Name = customerDto.Name,
            Email = customerDto.Email
        };
        _customers.Add(customer);
        //console _customers
        Console.WriteLine(_customers);

        return new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Email = customer.Email
        };
    }

    public void UpdateCustomer(int id, CreateCustomerDTO customerDto)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);
        if (customer != null)
        {
            customer.Name = customerDto.Name;
            customer.Email = customerDto.Email;
        }
    }
}