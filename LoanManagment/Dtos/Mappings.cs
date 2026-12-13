using LoanManagement.Models;

namespace LoanManagement.Dtos;

// Превръщат модел -> DTO. Заради "this" можем да пишем client.ToDto()
public static class Mappings
{
    public static ClientDto ToDto(this Client c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        PhoneNumber = c.PhoneNumber,
        Email = c.Email
    };

    public static LoanDto ToDto(this Loan l) => new()
    {
        Id = l.Id,
        ClientId = l.ClientId,
        ReceivedAt = l.ReceivedAt,
        TotalAmount = l.TotalAmount,
        ReturnedAmount = l.ReturnedAmount
    };

    public static ClientWithLoansDto ToDetailsDto(this Client c) => new()
    {
        Id = c.Id,
        FirstName = c.FirstName,
        LastName = c.LastName,
        PhoneNumber = c.PhoneNumber,
        Email = c.Email,
        // Оставащо = сума от (обща сума - върната сума) по всички заеми
        RemainingAmount = c.Loans.Sum(l => l.TotalAmount - l.ReturnedAmount),
        Loans = c.Loans.Select(l => l.ToDto()).ToList()
    };

    public static LoanWithClientDto ToDetailsDto(this Loan l) => new()
    {
        Id = l.Id,
        ClientId = l.ClientId,
        ReceivedAt = l.ReceivedAt,
        TotalAmount = l.TotalAmount,
        ReturnedAmount = l.ReturnedAmount,
        Client = l.Client?.ToDto()
    };
}