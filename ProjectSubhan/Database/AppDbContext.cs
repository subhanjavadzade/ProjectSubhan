// Data/AppDbContext.cs

using Microsoft.EntityFrameworkCore;
using PaymentHistorySystem.Api.Models;

namespace PaymentHistorySystem.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<PaymentHistory> PaymentHistories { get; set; }
}
