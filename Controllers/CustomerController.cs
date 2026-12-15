using CRMCustomerAPI.Data;
using CRMCustomerAPI.DTOs;
using CRMCustomerAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRMCustomerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController: ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetCustomers([FromQuery] string? search)
        {
            var query = _context.Customers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(c =>
                    EF.Functions.ILike(c.Name, pattern) ||
                    EF.Functions.ILike(c.Email, pattern));
            }

            var clientes = await query
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CustomerResponseDto(
                    c.Id, c.Name, c.Email, c.PhoneNumber, c.Company, c.CreatedAt))
                .ToListAsync();

            return Ok(clientes);
        }

        // GET: api/clientes/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CustomerResponseDto>> GetCustomer(int id)
        {
            var customer = await _context.Customers
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CustomerResponseDto(
                    c.Id, c.Name, c.Email, c.PhoneNumber, c.Company, c.CreatedAt))
                .FirstOrDefaultAsync();

            if (customer is null)
                return NotFound(new { message = $"Customer with ID {id} not found." });

            return Ok(customer);
        }

        // POST: api/clientes
        [HttpPost]
        public async Task<ActionResult<CustomerResponseDto>> CreateCustomer([FromBody] CustomerCreateDto dto)
        {
            var emailNormalizado = dto.Email.Trim().ToLowerInvariant();

            var emailExiste = await _context.Customers
                .AnyAsync(c => c.Email.ToLower() == emailNormalizado);

            if (emailExiste)
                return Conflict(new { message = "Customer already exists with that email address." });

            var customer = new Customer
            {
                Name = dto.Name.Trim(),
                Email = emailNormalizado,
                PhoneNumber = dto.PhoneNumber?.Trim(),
                Company = dto.Company?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            var response = new CustomerResponseDto(
                customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Company, customer.CreatedAt);

            return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, response);
        }

        // PUT: api/clientes/5
        [HttpPut("{id:int}")]
        public async Task<ActionResult<CustomerResponseDto>> UpdateCustomer(int id, [FromBody] CustomerUpdateDto dto)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
                return NotFound(new { message = $"Customer with ID {id} not found." });

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var emailNormalizado = dto.Email.Trim().ToLowerInvariant();
                var duplicado = await _context.Customers
                    .AnyAsync(c => c.Id != id && c.Email.ToLower() == emailNormalizado);

                if (duplicado)
                    return Conflict(new { message = "This email is already assigned to another customer." });

                customer.Email = emailNormalizado;
            }

            if (!string.IsNullOrWhiteSpace(dto.Name))
                customer.Name = dto.Name.Trim();

            if (dto.PhoneNumber is not null)
                customer.PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? null : dto.PhoneNumber.Trim();

            if (dto.Company is not null)
                customer.Company = string.IsNullOrWhiteSpace(dto.Company) ? null : dto.Company.Trim();

            await _context.SaveChangesAsync();

            return Ok(new CustomerResponseDto(
                customer.Id, customer.Name, customer.Email, customer.PhoneNumber, customer.Company, customer.CreatedAt));
        }

        // DELETE: api/clientes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
                return NotFound(new { message = $"Customer with ID {id} not found." });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
