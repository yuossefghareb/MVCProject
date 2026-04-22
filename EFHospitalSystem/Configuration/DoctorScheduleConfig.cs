using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFHospitalSystem.Configuration
{
    public class DoctorScheduleConfig : IEntityTypeConfiguration<DoctorSchedule>
    {
        public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
        {
                builder.HasCheckConstraint(
                 "CK_DoctorSchedule_Time",
                 "EndTime > StartTime"
             );
            builder.HasQueryFilter(e => !e.IsDeleted);
            builder
     .Property(x => x.Version)
     .IsRowVersion();


            builder
            .Property<DateTime>("CreatedAt");
        }
    }
}
