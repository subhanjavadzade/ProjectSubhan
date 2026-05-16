namespace PaymentHistorySystem.Api.DTOs;

public class PaymentHistoryGetDto
{
    public int Id { get; set; }

    public string UserName { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}