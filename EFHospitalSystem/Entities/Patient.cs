using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    public class Patient :BaseEntity
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public BloodType BloodType { get; set; }
        public List<MedicalDetail> Allergies { get; set; } = new();
        public List<MedicalDetail> ChronicConditions { get; set; } = new();

        public virtual List<Appointment> Appointments { get; set; } = new();

    }
}
