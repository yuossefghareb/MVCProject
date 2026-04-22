using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFHospitalSystem.Configuration
{
    public class MedicationConfig : IEntityTypeConfiguration<Medication>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Medication> builder)
        {
            builder.HasQueryFilter(e => !e.IsDeleted);
            builder
     .Property(x => x.Version)
     .IsRowVersion();

            builder
            .Property<DateTime>("CreatedAt");
        }
    }
}
