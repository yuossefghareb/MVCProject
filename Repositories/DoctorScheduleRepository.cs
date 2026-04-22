using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public class DoctorScheduleRepository : IDoctorScheduleRepository
    {
        private readonly HopspitalSystemDBContext _context;

        public DoctorScheduleRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }

        public void Add(DoctorSchedule schedule)
        {
            _context.DoctorSchedules.Add(schedule);
        }

        public void Delete(int id)
        {
            var schedule = GetById(id);
            if (schedule != null)
                _context.DoctorSchedules.Remove(schedule);
        }

        public List<DoctorSchedule> GetAll()
        {
            return _context.DoctorSchedules.ToList();
        }

        public DoctorSchedule GetById(int id)
        {
            return _context.DoctorSchedules.FirstOrDefault(s => s.ID == id);
        }

        public List<DoctorSchedule> GetByDoctorId(int doctorId)
        {
            return _context.DoctorSchedules
                .Where(s => s.DoctorID == doctorId)
                .ToList();
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(DoctorSchedule schedule)
        {
            _context.DoctorSchedules.Update(schedule);
        }
    }
}
