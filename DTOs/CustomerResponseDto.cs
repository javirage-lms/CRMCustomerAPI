namespace CRMCustomerAPI.DTOs
{
    public record CustomerResponseDto(
        int Id,
        string Name,
        string Email,
        string? PhoneNumber,
        string? Company,
        DateTime CreatedAt
    );
}
