

using Microsoft.AspNetCore.Mvc;
using PaymentHistorySystem.Api.DTOs;
using PaymentHistorySystem.Api.Services;

namespace PaymentHistorySystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentHistoriesController : ControllerBase
{
    private readonly IPaymentHistoryService _service;

    public PaymentHistoriesController(IPaymentHistoryService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PaymentHistoryCreateDto dto)
    {
        await _service.CreateAsync(dto);
        return Ok("Payment created");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PaymentHistoryUpdateDto dto)
    {
        await _service.UpdateAsync(id, dto);
        return Ok("Payment updated");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return Ok("Payment deleted");
    }
}
