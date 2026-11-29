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

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("Ck_Email", "Email like '_%@_%._%'");
                TB.HasCheckConstraint("Ck_Phone", "Len(Phone) And (Phone like '010%' Or Phone like '011%' Or Phone like '012%' Or Phone like '015%')");
            });

            builder.ComplexProperty(x => x.Address);
        }
    }
}