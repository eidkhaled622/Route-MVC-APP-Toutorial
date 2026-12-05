using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCAssignment.Models;

namespace MVCAssignment.Configurations
{
    public class MembershipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GetDate()");

            #region Relationships
            builder.HasOne(m => m.Members)
            .WithMany(m => m.Memberships)
            .HasForeignKey(x => x.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(m => m.Plans)
            .WithMany(m => m.Memberships)
            .HasForeignKey(x => x.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
            #endregion
        }
    }
}