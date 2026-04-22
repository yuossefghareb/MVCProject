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
    public class PatientConfig : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable(nameof(Patient));
            builder.ComplexProperty(p => p.Allergies);
            builder.ComplexProperty(p => p.ChronicConditions);
          
            builder
     .Property(x => x.Version)
     .IsRowVersion();


            builder
            .Property<DateTime>("CreatedAt");
        }
    }
}
