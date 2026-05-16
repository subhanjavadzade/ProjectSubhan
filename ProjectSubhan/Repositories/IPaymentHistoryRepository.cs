using PaymentHistorySystem.Api.Models;

namespace PaymentHistorySystem.Api.Repositories;

public interface IPaymentHistoryRepository
{
    Task<List<PaymentHistory>> GetAllAsync();

    Task<PaymentHistory?> GetByIdAsync(int id);

    Task AddAsync(PaymentHistory paymentHistory);

    Task UpdateAsync(PaymentHistory paymentHistory);

    Task DeleteAsync(PaymentHistory paymentHistory);
}