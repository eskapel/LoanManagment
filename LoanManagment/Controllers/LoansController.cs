using LoanManagement.Data;
using LoanManagement.Dtos;
using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Controllers;

[ApiController]
[Route("api/loans")]
public class LoansController : ControllerBase
{
    private readonly AppDbContext _context;

    public LoansController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/loans
    [HttpGet]
    public async Task<ActionResult<List<LoanWithClientDto>>> GetAll()
    {
        var loans = await _context.Loans
            .Include(l => l.Client)   // зареди и клиента
            .AsNoTracking()
            .ToListAsync();

        return loans.Select(l => l.ToDetailsDto()).ToList();
    }

    // GET /api/loans/4
    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanWithClientDto>> GetById(int id)
    {
        var loan = await _context.Loans
            .Include(l => l.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id);

        if (loan == null)
            return NotFound($"Заем с Id {id} не е намерен.");

        return loan.ToDetailsDto();
    }

    // POST /api/loans
    [HttpPost]
    public async Task<ActionResult<LoanWithClientDto>> Create(LoanDto dto)
    {
        var error = ValidateLoan(dto);
        if (error != null)
            return BadRequest(error);

        var client = await _context.Clients.FindAsync(dto.ClientId);
        if (client == null)
            return BadRequest($"Клиент с Id {dto.ClientId} не съществува.");

        var loan = new Loan
        {
            Client = client,
            ReceivedAt = dto.ReceivedAt,
            TotalAmount = dto.TotalAmount,
            ReturnedAmount = dto.ReturnedAmount
        };

        _context.Loans.Add(loan);
        await _context.SaveChangesAsync();

        return loan.ToDetailsDto();   // с данните за клиента, както в условието
    }

    // PUT /api/loans  (Id е в тялото на заявката)
    [HttpPut]
    public async Task<ActionResult<LoanDto>> Update(LoanDto dto)
    {
        var error = ValidateLoan(dto);
        if (error != null)
            return BadRequest(error);

        var loan = await _context.Loans.FindAsync(dto.Id);
        if (loan == null)
            return NotFound($"Заем с Id {dto.Id} не е намерен.");

        if (!await _context.Clients.AnyAsync(c => c.Id == dto.ClientId))
            return BadRequest($"Клиент с Id {dto.ClientId} не съществува.");

        loan.ClientId = dto.ClientId;
        loan.ReceivedAt = dto.ReceivedAt;
        loan.TotalAmount = dto.TotalAmount;
        loan.ReturnedAmount = dto.ReturnedAmount;
        await _context.SaveChangesAsync();

        return loan.ToDto();
    }

    // DELETE /api/loans?id=4  и  DELETE /api/loans/4
    [HttpDelete]
    public Task<ActionResult<LoanDto>> DeleteByQuery([FromQuery] int id) => Delete(id);

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<LoanDto>> Delete(int id)
    {
        var loan = await _context.Loans.FindAsync(id);
        if (loan == null)
            return NotFound($"Заем с Id {id} не е намерен.");

        _context.Loans.Remove(loan);
        await _context.SaveChangesAsync();

        return loan.ToDto();
    }

    // Връща текст на грешката или null, ако всичко е наред
    private static string? ValidateLoan(LoanDto dto)
    {
        if (dto.ReceivedAt == default) return "ReceivedAt е задължително.";
        if (dto.TotalAmount <= 0) return "TotalAmount трябва да е по-голямо от 0.";
        if (dto.ReturnedAmount < 0) return "ReturnedAmount не може да е отрицателно.";
        if (dto.ReturnedAmount > dto.TotalAmount) return "ReturnedAmount не може да е по-голямо от TotalAmount.";
        return null;
    }
}