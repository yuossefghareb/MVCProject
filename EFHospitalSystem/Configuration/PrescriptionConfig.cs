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
    public class PrescriptionConfig : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasKey(x => new { x.AppointmentId, x.MedicationId });
            builder.HasQueryFilter(e => !e.IsDeleted);
            builder
     .Property(x => x.Version)
     .IsRowVersion();


            builder
            .Property<DateTime>("CreatedAt");
        }
    }
}
