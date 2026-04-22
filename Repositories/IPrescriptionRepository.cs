using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;

namespace Repositories
{
    public interface IPrescriptionRepository
    {
        void Add(Prescription prescription);
        List<Prescription> GetByAppointmentId(int appointmentId);
        void Delete(int appointmentId, int medicationId);
        void Save();
    }
}
