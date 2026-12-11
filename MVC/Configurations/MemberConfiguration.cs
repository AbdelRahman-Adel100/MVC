using MVC.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVC.Configurations
{
    public class MemberConfiguration : UserConfiguration<Member>, IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.ToTable("Members");

            

            builder.Property(b => b.CreatedAt)
                .HasColumnName("JoinDate")
                .HasDefaultValueSql("GetDate()");


            //builder.HasMany(b => b.MemberSubscriptions)
            //    .WithOne(b => b.Member)
            //    .HasForeignKey(b => b.MemberID)
            //    .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
