using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Models;

public class Client
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    // Един клиент има много заеми
    public List<Loan> Loans { get; set; } = new();
}