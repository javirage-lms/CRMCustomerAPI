using System.ComponentModel.DataAnnotations;

namespace CRMCustomerAPI.DTOs
{
    public record CustomerUpdateDto(
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        string? Name,

        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(150)]
        string? Email,

        [Phone(ErrorMessage = "Invalid phone number format.")]
        [StringLength(20)]
        string? PhoneNumber,

        [StringLength(100)]
        string? Company
    );
}
