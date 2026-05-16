// Repositories/PaymentHistoryRepository.cs

using Microsoft.EntityFrameworkCore;
using PaymentHistorySystem.Api.Data;
using PaymentHistorySystem.Api.Models;


namespace PaymentHistorySystem.Api.Repositories;

public class PaymentHistoryRepository : IPaymentHistoryRepository
{
    private readonly AppDbContext _context;

    public PaymentHistoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PaymentHistory>> GetAllAsync()
    {
        return await _context.PaymentHistories.ToListAsync();
    }

    public async Task<PaymentHistory?> GetByIdAsync(int id)
    {
        return await _context.PaymentHistories.FindAsync(id);
    }

    public async Task AddAsync(PaymentHistory paymentHistory)
    {
        await _context.PaymentHistories.AddAsync(paymentHistory);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(PaymentHistory paymentHistory)
    {
        _context.PaymentHistories.Update(paymentHistory);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(PaymentHistory paymentHistory)
    {
        _context.PaymentHistories.Remove(paymentHistory);
        await _context.SaveChangesAsync();
    }
}