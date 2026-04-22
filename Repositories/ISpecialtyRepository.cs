using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public interface ISpecialtyRepository
    {
        public void Add(Specialty specialty);
        public void Update(Specialty specialty);
        public void Delete(int id);
        public Specialty GetById(int id);
        public List<Specialty> GetAll();

        public int GetCount();

        public void Save();

    }
}
