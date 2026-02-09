using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase {
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService) {
        _customerService = customerService;
    }

    [HttpGet]
    public ActionResult<IEnumerable<CustomerResponseDto>> GetAllCustomers() {
        var customers = _customerService.GetAllCustomers();
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public ActionResult<CustomerResponseDto> GetCustomerById(int id) {
        var customer = _customerService.GetCustomerById(id);
        if (customer == null) {
            return NotFound();
        }
        return Ok(customer);
    }

    [HttpPost]
    public ActionResult<CustomerResponseDto> CreateCustomer([FromBody] CreateCustomerDTO customerDto) {
        var createdCustomer = _customerService.CreateCustomer(customerDto);
        return CreatedAtAction(nameof(GetCustomerById), new { id = createdCustomer.Id }, createdCustomer);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateCustomer(int id, [FromBody] CreateCustomerDTO customerDto) {
        var existingCustomer = _customerService.GetCustomerById(id);
        if (existingCustomer == null) {
            return NotFound();
        }
        _customerService.UpdateCustomer(id, customerDto);
        return NoContent();
    }
}