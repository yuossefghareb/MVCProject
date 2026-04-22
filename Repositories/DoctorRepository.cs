using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;
using Microsoft.EntityFrameworkCore;
using ViewModel.Doctor;

namespace Repositories
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly HopspitalSystemDBContext _context;
        public DoctorRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }
        public void Add(Doctor doctor)
        {
            _context.Doctors.Add(new Doctor
            {
                UserId = doctor.UserId,
                User = doctor.User,
                SpecialtyID = doctor.SpecialtyID,
                LicenseNumber = doctor.LicenseNumber,
                HireDate = doctor.HireDate,
                HourRate = doctor.HourRate

            });
        }

        public void Delete(int id)
        {
            Doctor doctor= GetById(id);
            if(doctor != null)
            {
                _context.Doctors.Remove(doctor);
            }
        }

        public List<Doctor> GetAll()
        {
           return _context.Doctors.ToList();
        }

        public List<Doctor> GetAllWithSpecialtyAsync()
        {
            return _context.Doctors.Include(d => d.Specialty).ToList();
        }

        public Doctor GetById(int id)
        {
            return _context.Doctors.FirstOrDefault(e => e.Id == id);
        }

        public int GetCount()
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Doctor doctor)
        {
            _context.Doctors.Update(doctor);
        }
    }
}
