using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    public class DoctorSchedule : BaseEntity
    {
        public int ID { get; set; }

        public int DoctorID { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public bool IsBooked { get; set; }

        public virtual Doctor Doctor { get; set; }

        public virtual Appointment Appointment { get; set; }
    }
}
