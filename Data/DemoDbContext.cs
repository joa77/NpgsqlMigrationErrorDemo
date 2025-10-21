using Demo.Models;
using Microsoft.EntityFrameworkCore;

namespace Demo.Data;

public class DemoDbContext : DbContext
{
    public DemoDbContext(DbContextOptions<DemoDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>().ToTable("accounts");

        modelBuilder.Entity<Account>().HasDiscriminator(account => account.Discriminator)
            .HasValue<BankAccount>(AccountDiscriminator.BankAccount)
            .HasValue<CashAccount>(AccountDiscriminator.CashAccount)
            .IsComplete();
    }
}