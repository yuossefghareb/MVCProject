using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;
using ViewModel.Patient;

namespace Repositories
{
    public class PatientRepository : IPatientRepository
    {
        private readonly HopspitalSystemDBContext _context;
        public PatientRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }

        void IPatientRepository.Add(Patient patient)
        {
            _context.Patients.Add(patient);
        }

        void IPatientRepository.Delete(int id)
        {
            throw new NotImplementedException();
        }

        List<Patient> IPatientRepository.GetAll()
        {
            throw new NotImplementedException();
        }

        Patient IPatientRepository.GetById(int id)
        {
            throw new NotImplementedException();
        }

        int IPatientRepository.GetCount()
        {
            throw new NotImplementedException();
        }

        void IPatientRepository.Save()
        {
             _context.SaveChanges();    
        }

        void IPatientRepository.Update(Patient patient)
        {
            throw new NotImplementedException();
        }
    }
}
