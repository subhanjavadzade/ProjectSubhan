using PaymentHistorySystem.Api.DTOs;

namespace PaymentHistorySystem.Api.Services;

public interface IPaymentHistoryService
{
    Task<List<PaymentHistoryGetDto>> GetAllAsync();

    Task<PaymentHistoryGetDto?> GetByIdAsync(int id);

    Task CreateAsync(PaymentHistoryCreateDto dto);

    Task UpdateAsync(int id, PaymentHistoryUpdateDto dto);

    Task DeleteAsync(int id);
}