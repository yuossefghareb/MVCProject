using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public interface IAppointmentRepository
    {
        void Add(Appointment appointment);
        void Update(Appointment appointment);
        void Delete(int id);
        Appointment GetById(int id);
        List<Appointment> GetAll();
        List<Appointment> GetAllWithDetails();
        void Save();
    }
}
