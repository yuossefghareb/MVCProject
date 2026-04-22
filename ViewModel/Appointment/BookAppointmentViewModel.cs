using System.ComponentModel.DataAnnotations;
using EFHospitalSystem.Entities;

namespace ViewModel.Appointment
{
    public class BookAppointmentViewModel
    {
       
        public int? SpecialtyId { get; set; }
        public List<Specialty> Specialties { get; set; }

        public int? DoctorId { get; set; }
        public List<DoctorViewModel> Doctors { get; set; }

        public DateTime? SelectedDate { get; set; }
        public int? ScheduleId { get; set; }

        public List<TimeSlotViewModel> AvailableTimeSlots { get; set; }
        public AppointmentSummaryViewModel Summary { get; set; }
    }

    public class DoctorViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialty { get; set; }
        public string ProfileImage { get; set; }
        public decimal HourRate { get; set; }
        public int Experience { get; set; }
        public string Bio { get; set; }
    }

    public class TimeSlotViewModel
    {
        public int ScheduleId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string DisplayTime { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class AppointmentSummaryViewModel
    {
        public string DoctorName { get; set; }
        public string SpecialtyName { get; set; }
        public DateTime Date { get; set; }
        public string Time { get; set; }
        public decimal Fee { get; set; }
        public string Location { get; set; }
    }
}