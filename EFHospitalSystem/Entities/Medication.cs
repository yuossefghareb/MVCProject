using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFHospitalSystem.Entities
{
    public class Medication :BaseEntity
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string GenericName { get; set; }

        public ICollection<Prescription> Prescriptions { get; set; }

    }
}
