using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace EFHospitalSystem.Entities
{
    public enum Gender { Male, Female }
    public enum BloodType { A_Positive, A_Negative, B_Positive, B_Negative, O_Positive, O_Negative, AB_Positive, AB_Negative }
    public enum AppointmentStatus { Pending, Confirmed, Completed, Cancelled }

    public enum Status
    {
        Scheduled,
        Completed,
        Cancelled
    }

    
    public class MedicalDetail
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Severity { get; set; } // e.g., Low, Medium, High
    }
}
