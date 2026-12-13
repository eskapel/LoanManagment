using System.ComponentModel.DataAnnotations;

namespace LoanManagement.Dtos;

// Вход за POST/PUT и изход за POST/PUT/DELETE на клиент
public class ClientDto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;
}

// Изход за GET /api/clients: клиент + оставаща сума + заеми
public class ClientWithLoansDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal RemainingAmount { get; set; }
    public List<LoanDto> Loans { get; set; } = new();
}

// Вход за POST/PUT и изход за PUT/DELETE на заем
public class LoanDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public DateTime ReceivedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal ReturnedAmount { get; set; }
}

// Изход за GET /api/loans и POST /api/loans: заем + клиент
public class LoanWithClientDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public DateTime ReceivedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal ReturnedAmount { get; set; }
    public ClientDto? Client { get; set; }
}