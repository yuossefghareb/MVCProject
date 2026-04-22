using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    public class Prescription :BaseEntity
    {
        public int AppointmentId { get; set; }

        public int MedicationId { get; set; }

        public string Dosage { get; set; }

        public string Frequency { get; set; }

        public virtual Appointment Appointment { get; set; }

        public virtual Medication Medication { get; set; }
    }

}
