using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using ViewModel.Doctor;

namespace Repositories
{
    public interface IDoctorRepository
    {
        public void Add(Doctor doctor);
        public void Update(Doctor doctor);
        public void Delete(int id);
        public Doctor GetById(int id);
        public List<Doctor> GetAll();

        public int GetCount();

      public List<Doctor>  GetAllWithSpecialtyAsync();

        public void Save();

    }
}
