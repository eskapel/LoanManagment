using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Models;

public class Loan
{
    public int Id { get; set; }

    public int ClientId { get; set; }     // външен ключ към Client
    public Client? Client { get; set; }   // клиентът, на когото е заемът

    public DateTime ReceivedAt { get; set; }

    [Precision(18, 2)]
    public decimal TotalAmount { get; set; }      // пълна сума

    [Precision(18, 2)]
    public decimal ReturnedAmount { get; set; }   // вече върната сума
}