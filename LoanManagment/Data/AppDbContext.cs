using LoanManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LoanManagement.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; } = null!;   // таблица Clients
    public DbSet<Loan> Loans { get; set; } = null!;       // таблица Loans

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // По желание: датите се връщат като UTC (с "Z" накрая), както в примерите
        modelBuilder.Entity<Loan>()
            .Property(l => l.ReceivedAt)
            .HasConversion(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
    }
}