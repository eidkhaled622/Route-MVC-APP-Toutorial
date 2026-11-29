using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCAssignment.Entites;

namespace MVCAssignment.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T>
        where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(GU => GU.Name)
            .HasMaxLength(50);

            builder.Property(GU => GU.Phone)
            .HasMaxLength(11);

            builder.HasIndex(GU => GU.Email)
            .IsUnique();

            builder.HasIndex(GU => GU.Phone)
            .IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    $"CK_{typeof(T).Name}_Email",
                    "Email LIKE '_%@_%._%'");

                t.HasCheckConstraint(
                    $"CK_{typeof(T).Name}_Phone",
                    "Phone LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });

            builder.ComplexProperty(x => x.Address);
        }
    }
}