using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCAssignment.Models;

namespace MVCAssignment.Configurations
{
    public class TrainerConfiguration : GymUserConfiguration<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(t => t.CreatedAt).HasDefaultValueSql("GetDate()");

            #region Relations
            builder.HasMany(t => t.Sessions)
            .WithOne(s => s.Trainer)
            .HasForeignKey(x => x.TrainerId)
            .OnDelete(DeleteBehavior.Cascade);
            #endregion

            base.Configure(builder);
        }
    }
}