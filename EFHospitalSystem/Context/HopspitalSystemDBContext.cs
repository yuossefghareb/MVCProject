using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Configuration;
using EFHospitalSystem.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EFHospitalSystem.Context
{
    public class HopspitalSystemDBContext : IdentityDbContext<ApplicationUser>
    {

        public HopspitalSystemDBContext(DbContextOptions<HopspitalSystemDBContext> options) : base(options)
        {
        }

       
        public DbSet<Entities.Patient> Patients { get; set; }
        public DbSet<Entities.Doctor> Doctors { get; set; }
        public DbSet<Entities.Appointment> Appointments { get; set; }
        public DbSet<Entities.DoctorSchedule> DoctorSchedules { get; set; }
        public DbSet<Entities.Medication> Medications { get; set; }
        public DbSet<Entities.Prescription> Prescriptions { get; set; }

        public DbSet<Specialty> Specialties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new AppointmentConfig());
            modelBuilder.ApplyConfiguration(new PrescriptionConfig());
            modelBuilder.ApplyConfiguration(new PatientConfig());
            modelBuilder.ApplyConfiguration(new DoctorConfig());

        }


        public override int SaveChanges()
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("CreatedAt").CurrentValue = DateTime.UtcNow;
                    entry.Entity.LastModified = DateTime.UtcNow;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModified = DateTime.UtcNow;
                }
            }

            return base.SaveChanges();
        }

       
        
    }
}
