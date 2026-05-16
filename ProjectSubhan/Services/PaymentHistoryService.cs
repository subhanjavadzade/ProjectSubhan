// Services/PaymentHistoryService.cs

using PaymentHistorySystem.Api.DTOs;
using PaymentHistorySystem.Api.Models;
using PaymentHistorySystem.Api.Repositories;

namespace PaymentHistorySystem.Api.Services;

public class PaymentHistoryService : IPaymentHistoryService
{
    private readonly IPaymentHistoryRepository _repository;

    public PaymentHistoryService(IPaymentHistoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PaymentHistoryGetDto>> GetAllAsync()
    {
        var payments = await _repository.GetAllAsync();

        return payments.Select(x => new PaymentHistoryGetDto
        {
            Id = x.Id,
            UserName = x.UserName,
            Amount = x.Amount,
            PaymentDate = x.PaymentDate,
            Description = x.Description,
            Status = x.Status
        }).ToList();
    }

    public async Task<PaymentHistoryGetDto?> GetByIdAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment == null)
            return null;

        return new PaymentHistoryGetDto
        {
            Id = payment.Id,
            UserName = payment.UserName,
            Amount = payment.Amount,
            PaymentDate = payment.PaymentDate,
            Description = payment.Description,
            Status = payment.Status
        };
    }

    public async Task CreateAsync(PaymentHistoryCreateDto dto)
    {
        var payment = new PaymentHistory
        {
            UserName = dto.UserName,
            Amount = dto.Amount,
            PaymentDate = dto.PaymentDate,
            Description = dto.Description,
            Status = dto.Status
        };

        await _repository.AddAsync(payment);
    }

    public async Task UpdateAsync(int id, PaymentHistoryUpdateDto dto)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment == null)
            return;

        payment.UserName = dto.UserName;
        payment.Amount = dto.Amount;
        payment.PaymentDate = dto.PaymentDate;
        payment.Description = dto.Description;
        payment.Status = dto.Status;

        await _repository.UpdateAsync(payment);
    }

    public async Task DeleteAsync(int id)
    {
        var payment = await _repository.GetByIdAsync(id);

        if (payment == null)
            return;

        await _repository.DeleteAsync(payment);
    }
}