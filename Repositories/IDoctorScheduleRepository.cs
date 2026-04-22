using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public interface IDoctorScheduleRepository
    {
        void Add(DoctorSchedule schedule);
        void Update(DoctorSchedule schedule);
        void Delete(int id);
        DoctorSchedule GetById(int id);
        List<DoctorSchedule> GetAll();
        List<DoctorSchedule> GetByDoctorId(int doctorId);
        void Save();
    }
}
