using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;

using EFHospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFHospitalSystem.Configuration
{
    public class AppointmentConfig : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.HasKey(a => a.ID);

            builder.HasOne(a=>a.DoctorSchedule).WithOne(b=>b.Appointment)
                .HasForeignKey<Appointment>(a => a.ScheduleId).OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(a=>a.Prescriptions).WithOne(p => p.Appointment)
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);

           builder.HasQueryFilter(e => !e.IsDeleted);

         builder
           .Property(x => x.Version)
           .IsRowVersion();





        }
    }
}
