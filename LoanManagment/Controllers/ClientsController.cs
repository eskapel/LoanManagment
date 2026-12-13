using LoanManagement.Data;
using LoanManagement.Dtos;
using LoanManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Controllers;

[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/clients
    [HttpGet]
    public async Task<ActionResult<List<ClientWithLoansDto>>> GetAll()
    {
        var clients = await _context.Clients
            .Include(c => c.Loans)   // зареди и заемите
            .AsNoTracking()          // само четем -> по-бързо
            .ToListAsync();

        return clients.Select(c => c.ToDetailsDto()).ToList();
    }

    // GET /api/clients/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientWithLoansDto>> GetById(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Loans)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return NotFound($"Клиент с Id {id} не е намерен.");

        return client.ToDetailsDto();
    }

    // POST /api/clients
    [HttpPost]
    public async Task<ActionResult<ClientDto>> Create(ClientDto dto)
    {
        var client = new Client
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return client.ToDto();
    }

    // PUT /api/clients  (Id е в тялото на заявката)
    [HttpPut]
    public async Task<ActionResult<ClientDto>> Update(ClientDto dto)
    {
        var client = await _context.Clients.FindAsync(dto.Id);
        if (client == null)
            return NotFound($"Клиент с Id {dto.Id} не е намерен.");

        client.FirstName = dto.FirstName;
        client.LastName = dto.LastName;
        client.PhoneNumber = dto.PhoneNumber;
        client.Email = dto.Email;
        await _context.SaveChangesAsync();

        return client.ToDto();
    }

    // DELETE /api/clients?id=1
    // (в условието пише просто DELETE /api/clients, затова поддържаме и двата вида)
    [HttpDelete]
    public Task<ActionResult<ClientDto>> DeleteByQuery([FromQuery] int id) => Delete(id);

    // DELETE /api/clients/1
    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ClientDto>> Delete(int id)
    {
        var client = await _context.Clients
            .Include(c => c.Loans)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (client == null)
            return NotFound($"Клиент с Id {id} не е намерен.");

        // Правилото от условието: клиент със задължения не се трие
        var remaining = client.Loans.Sum(l => l.TotalAmount - l.ReturnedAmount);
        if (remaining > 0)
            return BadRequest($"Клиентът има неизплатени задължения ({remaining}) и не може да бъде изтрит.");

        _context.Clients.Remove(client);   // напълно погасените му заеми се трият каскадно
        await _context.SaveChangesAsync();

        return client.ToDto();
    }
}