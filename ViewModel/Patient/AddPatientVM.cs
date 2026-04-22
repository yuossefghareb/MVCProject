using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFHospitalSystem.Entities;
using Microsoft.AspNetCore.Http;
using ViewModel.Doctor;

namespace ViewModel.Patient
{
    public class AddPatientVM
    {
        public string FullName { get; set; }

        public string NationalId { get; set; }

        public DateTime DateOfBirth { get; set; }

        public Gender Gender { get; set; }
        public IFormFileCollection Attachment { get; set; }
        public string ProfileImage { get; set; } = string.Empty;

        public BloodType BloodType { get; set; }
        public List<MedicalDetail> Allergies { get; set; } = new();
        public List<MedicalDetail> ChronicConditions { get; set; } = new();

    }
}
