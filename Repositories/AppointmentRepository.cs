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
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly HopspitalSystemDBContext _context;

        public AppointmentRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }

        public void Add(Appointment appointment)
        {
            _context.Appointments.Add(appointment);
        }

        public void Delete(int id)
        {
            var app = GetById(id);
            if (app != null)
                _context.Appointments.Remove(app);
        }

        public List<Appointment> GetAll()
        {
            return _context.Appointments.ToList();
        }

        public List<Appointment> GetAllWithDetails()
        {
            return _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.DoctorSchedule)
                .ThenInclude(s => s.Doctor)
                .ToList();
        }

        public Appointment GetById(int id)
        {
            return _context.Appointments.FirstOrDefault(a => a.ID == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Appointment appointment)
        {
            _context.Appointments.Update(appointment);
        }
    }
}
