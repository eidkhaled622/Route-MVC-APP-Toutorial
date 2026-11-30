using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVCAssignment.Models;

namespace MVCAssignment.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(x =>
            {
                x.HasCheckConstraint("Ck_Capacity", "Capacity between 1 And 25");
                x.HasCheckConstraint("Ck_EndDate", "EndDate > StartDate");
            }

            );
        }
    }
}