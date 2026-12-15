using Microsoft.EntityFrameworkCore;
using CRMCustomerAPI.Models;
using System.Reflection.Emit;

namespace CRMCustomerAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(c => c.Email)
                  .IsUnique()
                  .HasDatabaseName("ix_customer_email");

            entity.HasIndex(c => c.Name)
                  .HasDatabaseName("ix_customer_name");
        });
    }
}