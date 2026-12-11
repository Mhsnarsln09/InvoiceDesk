using InvoiceDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InvoiceDesk.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(customer => customer.Title).HasMaxLength(200);
        builder.Property(customer => customer.TaxNumber).HasMaxLength(11);
        builder.Property(customer => customer.Email).HasMaxLength(320);
        builder.HasIndex(customer => customer.TaxNumber).IsUnique();
    }
}