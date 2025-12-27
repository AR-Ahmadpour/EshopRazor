using EshopRazor.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopRazor.Infrastructure.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Orders)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Status).HasMaxLength(50).IsRequired();
            builder.Property(x => x.Total).HasPrecision(18, 2);

            builder.Property(x => x.RecipientName).HasMaxLength(150);
            builder.Property(x => x.AddressLine).HasMaxLength(300);
            builder.Property(x => x.City).HasMaxLength(120);
            builder.Property(x => x.PostalCode).HasMaxLength(20);
            builder.Property(x => x.Phone).HasMaxLength(20);
        }
    }
}
