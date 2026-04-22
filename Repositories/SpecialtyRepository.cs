using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public class SpecialtyRepository : ISpecialtyRepository
    {
        private readonly HopspitalSystemDBContext _context;
        public SpecialtyRepository(HopspitalSystemDBContext context)
        {
            _context = context;
        }
        public void Add(Specialty specialty)
        {
             _context.Specialties.Add(specialty);
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Specialty> GetAll()
        {
            return  _context.Specialties.ToList();
        }

        public Specialty GetById(int id)
        {
            throw new NotImplementedException();
        }

        public int GetCount()
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
           _context.SaveChanges();
        }

        public void Update(Specialty specialty)
        {
            throw new NotImplementedException();
        }
    }
}
