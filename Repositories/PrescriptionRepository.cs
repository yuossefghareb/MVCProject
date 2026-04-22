using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class PrescriptionRepository : IPrescriptionRepository
    {
        private readonly HopspitalSystemDBContext _context;

        public PrescriptionRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }

        public void Add(Prescription prescription)
        {
            _context.Prescriptions.Add(prescription);
        }

        public List<Prescription> GetByAppointmentId(int appointmentId)
        {
            return _context.Prescriptions
                .Include(p => p.Medication)
                .Where(p => p.AppointmentId == appointmentId)
                .ToList();
        }

        public void Delete(int appointmentId, int medicationId)
        {
            var pres = _context.Prescriptions
                .FirstOrDefault(p => p.AppointmentId == appointmentId && p.MedicationId == medicationId);

            if (pres != null)
                _context.Prescriptions.Remove(pres);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
