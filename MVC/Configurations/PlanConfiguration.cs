using MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("Plans");

            builder.Property(b => b.CreatedAt)
          .HasDefaultValueSql("GetDate()");


            builder.ToTable(b =>
            {
                b.HasCheckConstraint("CK_DurationDays", "[DurationDays] between 1 and 365");
            });
        }
    }
}
