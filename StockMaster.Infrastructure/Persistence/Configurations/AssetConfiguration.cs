using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockMaster.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StockMaster.Infrastructure.Persistence.Configurations
{
    public class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {

        public void Configure(EntityTypeBuilder<Asset> builder)
        {
            builder.HasKey(x => x.Id);


            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.SerialNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);
        }
    }
}
