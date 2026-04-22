using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using ViewModel.Doctor;
using ViewModel.Patient;

namespace Repositories
{
    public interface IPatientRepository
    {
        public void Add(Patient patient);
        public void Update(Patient patient);
        public void Delete(int id);
        public Patient GetById(int id);
        public List<Patient> GetAll();

        public int GetCount();

     

        public void Save();
    }
}
