using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    public class Doctor  :BaseEntity
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public ApplicationUser User { get; set; }


        public int SpecialtyID { get; set; }
        public string LicenseNumber { get; set; }

        public DateTime HireDate { get; set; }

        public double HourRate { get; set; }

        public virtual Specialty Specialty { get; set; }


    }
}
