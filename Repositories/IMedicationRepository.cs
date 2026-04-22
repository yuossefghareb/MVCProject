using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public interface IMedicationRepository
    {
        void Add(Medication medication);
        void Update(Medication medication);
        void Delete(int id);
        Medication GetById(int id);
        List<Medication> GetAll();
        void Save();
    }
}
