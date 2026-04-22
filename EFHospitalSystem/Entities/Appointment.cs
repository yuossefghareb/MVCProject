using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    
    public class Appointment :BaseEntity
    {
        public int ID { get; set; }

        public int PatientID { get; set; }

      

        public Status status { get; set; }

        public string CancellationReason { get; set; }

        public int ScheduleId { get; set; }

        public virtual DoctorSchedule DoctorSchedule { get; set; }
        public ICollection<Prescription> Prescriptions { get; set; }

        public virtual Patient Patient { get; set; }   



    }
}
