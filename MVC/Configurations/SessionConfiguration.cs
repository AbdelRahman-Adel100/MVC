using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entities;

namespace MVC.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(b => b.CreatedAt)
                    .HasDefaultValueSql("GetDate()");

            builder.ToTable(b =>
            {
                b.HasCheckConstraint("CK_Capacity", "[Capacity] between 1 and 25");
                b.HasCheckConstraint("CK_EndAndStart", "[EndDate] > [StartDate]");
            });

        }
    }
}
