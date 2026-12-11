using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entities;

namespace MVC.Configurations
{
    public class TrainerConfiguration : UserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);


            builder.Property(b => b.CreatedAt)
                .HasDefaultValueSql("GetDate()");

            builder.Property(b => b.HireDate)
                .HasDefaultValueSql("GetDate()");
        }
    }
}