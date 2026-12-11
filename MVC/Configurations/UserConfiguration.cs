using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.Entities;

namespace MVC.Configurations
{
    public class UserConfiguration<T> : IEntityTypeConfiguration<T> where T : User
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(b => b.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(b => b.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(b => b.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.Property(b => b.Email).IsUnicode();
            builder.Property(b => b.Phone).IsUnicode();

            builder.ComplexProperty(b => b.Address);

            builder.ToTable(b =>
            {
                b.HasCheckConstraint("CK_Phone", "[Phone] LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
                b.HasCheckConstraint("CK_Email", "[Email] LIKE '_%@_%._%'");
            });

        }

        internal void Configure(EntityTypeBuilder<Member> builder)
        {
            throw new NotImplementedException();
        }
    }
}
