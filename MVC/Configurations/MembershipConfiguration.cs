using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entities;

namespace MVC.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
    {
        public void Configure(EntityTypeBuilder<Membership> builder)
        {

            builder.Property(b => b.CreatedAt)
                    .HasDefaultValueSql("GetDate()");

            builder.HasOne(b => b.Member)
                .WithMany(b => b.MemberSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(b => b.Plan)
                .WithMany(b => b.PlanSubscriptions)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
