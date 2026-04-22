using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public class MedicationRepository : IMedicationRepository
    {
        private readonly HopspitalSystemDBContext _context;

        public MedicationRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }

        public void Add(Medication medication)
        {
            _context.Medications.Add(medication);
        }

        public void Delete(int id)
        {
            var med = GetById(id);
            if (med != null)
                _context.Medications.Remove(med);
        }

        public List<Medication> GetAll()
        {
            return _context.Medications.ToList();
        }

        public Medication GetById(int id)
        {
            return _context.Medications.FirstOrDefault(m => m.ID == id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Medication medication)
        {
            _context.Medications.Update(medication);
        }
    }
}
