using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using Microsoft.AspNetCore.Http;

namespace ViewModel.Doctor
{
   
    public class AddDoctorVM
    {
        public string FullName { get; set; }

        public string NationalId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }

        public IFormFileCollection? Attachment { get; set; }
        public string? ProfileImage { get; set; }

        public int SpecialtyID { get; set; }
        public string LicenseNumber { get; set; }

        public DateTime HireDate { get; set; }

        public double HourRate { get; set; }

    }
}
