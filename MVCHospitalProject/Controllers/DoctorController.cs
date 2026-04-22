using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;
using ViewModel.Doctor;
using ViewModel.Appointment;

namespace MVCHospitalProject.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly HopspitalSystemDBContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DoctorController(HopspitalSystemDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ==================== DASHBOARD ====================

        // GET: Doctor/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound("Doctor record not found");
            }

            // Get today's appointments
            var today = DateTime.Today;
            var todayAppointments = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorSchedule.DoctorID == doctor.Id &&
                           a.DoctorSchedule.StartTime.Date == today &&
                           a.status == Status.Scheduled)
                .OrderBy(a => a.DoctorSchedule.StartTime)
                .ToListAsync();

            // Get upcoming appointments (next 7 days)
            var upcomingAppointments = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorSchedule.DoctorID == doctor.Id &&
                           a.DoctorSchedule.StartTime > DateTime.Now &&
                           a.status == Status.Scheduled)
                .OrderBy(a => a.DoctorSchedule.StartTime)
                .Take(10)
                .ToListAsync();

            // Get statistics
            var stats = new DoctorDashboardStats
            {
                TotalPatients = await _context.Appointments
                    .Where(a => a.DoctorSchedule.DoctorID == doctor.Id && a.status == Status.Completed)
                    .Select(a => a.PatientID)
                    .Distinct()
                    .CountAsync(),

                TotalAppointments = await _context.Appointments
                    .CountAsync(a => a.DoctorSchedule.DoctorID == doctor.Id),

                CompletedAppointments = await _context.Appointments
                    .CountAsync(a => a.DoctorSchedule.DoctorID == doctor.Id && a.status == Status.Completed),

                TodayAppointments = todayAppointments.Count,

                UpcomingAppointments = upcomingAppointments.Count,

                TotalEarnings = await _context.Appointments
                    .Where(a => a.DoctorSchedule.DoctorID == doctor.Id && a.status == Status.Completed)
                    .SumAsync(a => (decimal)a.DoctorSchedule.Doctor.HourRate),

                AverageRating = 4.8 // يمكن إضافة نظام تقييم
            };

            var model = new DoctorDashboardViewModel
            {
                Doctor = doctor,
                TodayAppointments = todayAppointments,
                UpcomingAppointments = upcomingAppointments,
                Stats = stats,
                TodayDate = DateTime.Now,
                WelcomeMessage = GetWelcomeMessage()
            };

            return View(model);
        }

        // ==================== SCHEDULE MANAGEMENT ====================

        // GET: Doctor/MySchedule
        // GET: Doctor/MySchedule
        public async Task<IActionResult> MySchedule(DateTime? date)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.UserId == user.Id && !d.IsDeleted);  // ✅ إضافة شرط IsDeleted

            if (doctor == null)
            {
                return NotFound();
            }

            var selectedDate = date ?? DateTime.Today;
            var startOfWeek = selectedDate.AddDays(-(int)selectedDate.DayOfWeek + (int)DayOfWeek.Monday);
            var endOfWeek = startOfWeek.AddDays(7);

            // ✅ جلب الجداول غير المحذوفة فقط
            var schedules = await _context.DoctorSchedules
                .Where(s => s.DoctorID == doctor.Id &&
                           s.StartTime >= startOfWeek &&
                           s.StartTime < endOfWeek &&
                           !s.IsDeleted)  // ✅ إضافة شرط IsDeleted
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            // ✅ جلب المواعيد للجداول غير المحذوفة فقط
            var appointments = await _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorSchedule.DoctorID == doctor.Id &&
                           a.DoctorSchedule.StartTime >= startOfWeek &&
                           a.DoctorSchedule.StartTime < endOfWeek &&
                           !a.IsDeleted &&  // ✅ إضافة شرط IsDeleted
                           a.DoctorSchedule != null &&
                           !a.DoctorSchedule.IsDeleted)  // ✅ إضافة شرط IsDeleted للـ Schedule
                .ToDictionaryAsync(a => a.ScheduleId);

            var model = new DoctorScheduleViewModel
            {
                DoctorId = doctor.Id,
                CurrentDate = selectedDate,
                WeekDays = GetWeekDays(startOfWeek),
                TimeSlots = GenerateTimeSlots(),
                Schedules = schedules,
                Appointments = appointments
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSchedule([FromForm] string date, [FromForm] string startTime, [FromForm] string endTime)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

                if (doctor == null)
                {
                    return Json(new { success = false, message = "Doctor not found" });
                }

                // تحويل التاريخ والوقت بشكل صحيح
                if (!DateTime.TryParse(date, out DateTime selectedDate))
                {
                    return Json(new { success = false, message = "Invalid date format" });
                }

                if (!TimeSpan.TryParse(startTime, out TimeSpan start))
                {
                    return Json(new { success = false, message = "Invalid start time format" });
                }

                if (!TimeSpan.TryParse(endTime, out TimeSpan end))
                {
                    return Json(new { success = false, message = "Invalid end time format" });
                }

                var startDateTime = selectedDate.Date + start;
                var endDateTime = selectedDate.Date + end;

                // التحقق من أن وقت البدء أقل من وقت الانتهاء
                if (startDateTime >= endDateTime)
                {
                    return Json(new { success = false, message = "Start time must be before end time" });
                }

                // التحقق من أن الوقت ليس في الماضي
                if (startDateTime < DateTime.Now)
                {
                    return Json(new { success = false, message = "Cannot add schedule for past time" });
                }

                // التحقق من عدم وجود تعارض
                var existing = await _context.DoctorSchedules
                    .AnyAsync(s => s.DoctorID == doctor.Id &&
                                  s.StartTime < endDateTime &&
                                  s.EndTime > startDateTime);

                if (existing)
                {
                    return Json(new { success = false, message = "Schedule overlaps with existing schedule" });
                }

                var schedule = new DoctorSchedule
                {
                    DoctorID = doctor.Id,
                    StartTime = startDateTime,
                    EndTime = endDateTime,
                    IsBooked = false,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    LastModified = DateTime.Now,
                    Version = new byte[0]
                };

                _context.DoctorSchedules.Add(schedule);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Schedule added successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // POST: Doctor/RemoveSchedule
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveSchedule([FromForm] int scheduleId)
        {
            try
            {
                var schedule = await _context.DoctorSchedules
                    .Include(s => s.Appointment)
                    .FirstOrDefaultAsync(s => s.ID == scheduleId && !s.IsDeleted);  // ✅ إضافة شرط IsDeleted

                if (schedule == null)
                {
                    return Json(new { success = false, message = "Schedule not found" });
                }

                if (schedule.IsBooked)
                {
                    return Json(new { success = false, message = "Cannot remove booked schedule" });
                }

                // ✅ Soft Delete - وضع علامة كمحذوف بدلاً من الحذف الفعلي
                schedule.IsDeleted = true;
                schedule.LastModified = DateTime.Now;

                _context.DoctorSchedules.Update(schedule);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Schedule removed successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }
        // ==================== APPOINTMENTS MANAGEMENT ====================

        // GET: Doctor/Appointments
        public async Task<IActionResult> Appointments(string status = "upcoming", DateTime? date = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound();
            }

            IQueryable<Appointment> query = _context.Appointments
                .Include(a => a.DoctorSchedule)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Where(a => a.DoctorSchedule.DoctorID == doctor.Id);

            // Filter by status
            switch (status.ToLower())
            {
                case "upcoming":
                    query = query.Where(a => a.status == Status.Scheduled && a.DoctorSchedule.StartTime > DateTime.Now);
                    break;
                case "today":
                    var today = DateTime.Today;
                    query = query.Where(a => a.DoctorSchedule.StartTime.Date == today && a.status == Status.Scheduled);
                    break;
                case "completed":
                    query = query.Where(a => a.status == Status.Completed);
                    break;
                case "cancelled":
                    query = query.Where(a => a.status == Status.Cancelled);
                    break;
                default:
                    query = query.Where(a => a.status == Status.Scheduled);
                    break;
            }

            // Filter by date
            if (date.HasValue)
            {
                query = query.Where(a => a.DoctorSchedule.StartTime.Date == date.Value.Date);
            }

            var appointments = await query
                .OrderBy(a => a.DoctorSchedule.StartTime)
                .ToListAsync();

            ViewBag.CurrentStatus = status;
            ViewBag.CurrentDate = date;

            return View(appointments);
        }

        // GET: Doctor/AppointmentDetails/{id}
        public async Task<IActionResult> AppointmentDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            var appointment = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                    .ThenInclude(s => s.Doctor)
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.Prescriptions)
                    .ThenInclude(p => p.Medication)
                .FirstOrDefaultAsync(a => a.ID == id && a.DoctorSchedule.DoctorID == doctor.Id);

            if (appointment == null)
            {
                return NotFound();
            }

            // Get patient medical history
            var previousAppointments = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .Where(a => a.PatientID == appointment.PatientID && a.ID != id)
                .OrderByDescending(a => a.DoctorSchedule.StartTime)
                .Take(5)
                .ToListAsync();

            var model = new AppointmentDetailsViewModel
            {
                Appointment = appointment,
                PreviousAppointments = previousAppointments,
                CanEdit = appointment.status == Status.Scheduled && appointment.DoctorSchedule.StartTime > DateTime.Now
            };

            return View(model);
        }

        // POST: Doctor/UpdateAppointmentStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointmentStatus(int id, Status status, string notes = null)
        {
            var appointment = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .FirstOrDefaultAsync(a => a.ID == id);

            if (appointment == null)
            {
                return Json(new { success = false, message = "Appointment not found" });
            }

            appointment.status = status;
            appointment.LastModified = DateTime.Now;

            if (status == Status.Completed)
            {
                appointment.DoctorSchedule.IsBooked = false;
            }
            else if (status == Status.Cancelled)
            {
                appointment.DoctorSchedule.IsBooked = false;
                appointment.CancellationReason = notes;
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = $"Appointment {status} successfully" });
        }

        // ==================== PATIENTS MANAGEMENT ====================

        // GET: Doctor/Patients
        public async Task<IActionResult> Patients(string search = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound();
            }

            var patientsQuery = _context.Appointments
                .Where(a => a.DoctorSchedule.DoctorID == doctor.Id && a.status == Status.Completed)
                .Select(a => a.Patient)
                .Distinct()
                .Include(p => p.User);

            if (!string.IsNullOrEmpty(search))
            {
                patientsQuery = (Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<Patient, ApplicationUser>)patientsQuery.Where(p => p.User.FullName.Contains(search) ||
                                                        p.User.NationalId.Contains(search));
            }

            var patients = await patientsQuery
                .OrderBy(p => p.User.FullName)
                .ToListAsync();

            // Get stats for each patient
            var patientStats = new Dictionary<int, PatientStats>();
            foreach (var patient in patients)
            {
                patientStats[patient.Id] = new PatientStats
                {
                    TotalVisits = await _context.Appointments
                        .CountAsync(a => a.PatientID == patient.Id && a.DoctorSchedule.DoctorID == doctor.Id && a.status == Status.Completed),
                    LastVisit = await _context.Appointments
                        .Where(a => a.PatientID == patient.Id && a.DoctorSchedule.DoctorID == doctor.Id)
                        .OrderByDescending(a => a.DoctorSchedule.StartTime)
                        .Select(a => a.DoctorSchedule.StartTime)
                        .FirstOrDefaultAsync(),
                    TotalPrescriptions = await _context.Prescriptions
                        .Include(p => p.Appointment)
                        .CountAsync(p => p.Appointment.PatientID == patient.Id && p.Appointment.DoctorSchedule.DoctorID == doctor.Id)
                };
            }

            ViewBag.PatientStats = patientStats;
            ViewBag.SearchTerm = search;

            return View(patients);
        }

        // GET: Doctor/PatientMedicalHistory/{id}
        public async Task<IActionResult> PatientMedicalHistory(int patientId)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
            {
                return NotFound();
            }

            var appointments = await _context.Appointments
                .Include(a => a.DoctorSchedule)
                .Include(a => a.Prescriptions)
                    .ThenInclude(p => p.Medication)
                .Where(a => a.PatientID == patientId && a.DoctorSchedule.DoctorID == doctor.Id)
                .OrderByDescending(a => a.DoctorSchedule.StartTime)
                .ToListAsync();

            var model = new PatientMedicalHistoryViewModel
            {
                Patient = patient,
                Appointments = appointments,
                Allergies = patient.Allergies?.ToList() ?? new List<MedicalDetail>(),
                ChronicConditions = patient.ChronicConditions?.ToList() ?? new List<MedicalDetail>()
            };

            return View(model);
        }

        // ==================== PRESCRIPTIONS ====================

        // GET: Doctor/Prescriptions
        public async Task<IActionResult> Prescriptions()
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound();
            }

            var prescriptions = await _context.Prescriptions
                .Include(p => p.Appointment)
                    .ThenInclude(a => a.Patient)
                        .ThenInclude(pat => pat.User)
                .Include(p => p.Appointment)
                    .ThenInclude(a => a.DoctorSchedule)
                .Include(p => p.Medication)
                .Where(p => p.Appointment.DoctorSchedule.DoctorID == doctor.Id)
                .OrderByDescending(p => p.Appointment.DoctorSchedule.StartTime)
                .ToListAsync();

            return View(prescriptions);
        }

        // GET: Doctor/CreatePrescription/{appointmentId}
        public async Task<IActionResult> CreatePrescription(int appointmentId)
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.UserId == user.Id);

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                .Include(a => a.DoctorSchedule)
                .FirstOrDefaultAsync(a => a.ID == appointmentId && a.DoctorSchedule.DoctorID == doctor.Id);

            if (appointment == null)
            {
                return NotFound();
            }

            var medications = await _context.Medications.ToListAsync();

            var model = new CreatePrescriptionViewModel
            {
                AppointmentId = appointmentId,
                PatientName = appointment.Patient.User.FullName,
                AppointmentDate = appointment.DoctorSchedule.StartTime,
                Medications = medications,
                PrescribedMedications = new List<PrescribedMedicationViewModel>()
            };

            return View(model);
        }

        // POST: Doctor/CreatePrescription
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePrescription(CreatePrescriptionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Medications = await _context.Medications.ToListAsync();
                return View(model);
            }

            foreach (var med in model.PrescribedMedications)
            {
                var prescription = new Prescription
                {
                    AppointmentId = model.AppointmentId,
                    MedicationId = med.MedicationId,
                    Dosage = med.Dosage,
                    Frequency = med.Frequency,
                    CreatedAt = DateTime.Now,
                    LastModified = DateTime.Now
                };

                _context.Prescriptions.Add(prescription);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Prescription added successfully";
            return RedirectToAction("AppointmentDetails", new { id = model.AppointmentId });
        }

        // ==================== PROFILE ====================

        // GET: Doctor/Profile
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .Include(d => d.Specialty)
                .FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound();
            }

            var model = new DoctorProfileViewModel
            {
                Id = doctor.Id,
                FullName = doctor.User.FullName,
                Email = doctor.User.Email,
                NationalId = doctor.User.NationalId,
                DateOfBirth = doctor.User.DateOfBirth,
                Gender = doctor.User.Gender,
                ProfileImage = doctor.User.ProfileImage,
                SpecialtyId = doctor.SpecialtyID,
                SpecialtyName = doctor.Specialty?.Name,
                LicenseNumber = doctor.LicenseNumber,
                HireDate = doctor.HireDate,
                HourRate = (decimal)doctor.HourRate,
                Experience = DateTime.Now.Year - doctor.HireDate.Year,
                Specialties = await _context.Specialties.ToListAsync()
            };

            return View(model);
        }

        // POST: Doctor/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(DoctorProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Specialties = await _context.Specialties.ToListAsync();
                return View("Profile", model);
            }

            var user = await _userManager.GetUserAsync(User);
            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.UserId == user.Id);

            if (doctor == null)
            {
                return NotFound();
            }

            // Update User
            doctor.User.FullName = model.FullName;
            doctor.User.DateOfBirth = model.DateOfBirth;
            doctor.User.Gender = model.Gender;

            // Update Doctor
            doctor.SpecialtyID = model.SpecialtyId;
            doctor.LicenseNumber = model.LicenseNumber;
            doctor.HourRate = (double)model.HourRate;

            await _userManager.UpdateAsync(doctor.User);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Profile updated successfully";
            return RedirectToAction("Profile");
        }

        // ==================== HELPER METHODS ====================

        private string GetWelcomeMessage()
        {
            var hour = DateTime.Now.Hour;
            if (hour < 12) return "Good Morning";
            if (hour < 17) return "Good Afternoon";
            return "Good Evening";
        }

        private List<DayOfWeekInfo> GetWeekDays(DateTime startOfWeek)
        {
            var days = new List<DayOfWeekInfo>();
            for (int i = 0; i < 7; i++)
            {
                var date = startOfWeek.AddDays(i);
                days.Add(new DayOfWeekInfo
                {
                    Date = date,
                    DayName = date.ToString("ddd"),
                    DayNumber = date.Day,
                    Month = date.ToString("MMM"),
                    IsToday = date.Date == DateTime.Today
                });
            }
            return days;
        }

        private List<TimeSlotInfo> GenerateTimeSlots()
        {
            var slots = new List<TimeSlotInfo>();
            var start = new TimeSpan(8, 0, 0); // 8 AM
            var end = new TimeSpan(20, 0, 0);  // 8 PM

            for (var time = start; time < end; time = time.Add(TimeSpan.FromMinutes(30)))
            {
                slots.Add(new TimeSlotInfo
                {
                    StartTime = time,
                    EndTime = time.Add(TimeSpan.FromMinutes(30)),
                    DisplayTime = $"{time:hh\\:mm} - {time.Add(TimeSpan.FromMinutes(30)):hh\\:mm}"
                });
            }
            return slots;
        }
    }

    // ==================== VIEW MODELS ====================

    public class DoctorDashboardStats
    {
        public int TotalPatients { get; set; }
        public int TotalAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int TodayAppointments { get; set; }
        public int UpcomingAppointments { get; set; }
        public decimal TotalEarnings { get; set; }
        public double AverageRating { get; set; }
    }

    public class DoctorDashboardViewModel
    {
        public Doctor Doctor { get; set; }
        public List<Appointment> TodayAppointments { get; set; }
        public List<Appointment> UpcomingAppointments { get; set; }
        public DoctorDashboardStats Stats { get; set; }
        public DateTime TodayDate { get; set; }
        public string WelcomeMessage { get; set; }
    }

    public class DoctorScheduleViewModel
    {
        public int DoctorId { get; set; }
        public DateTime CurrentDate { get; set; }
        public List<DayOfWeekInfo> WeekDays { get; set; }
        public List<TimeSlotInfo> TimeSlots { get; set; }
        public List<DoctorSchedule> Schedules { get; set; }
        public Dictionary<int, Appointment> Appointments { get; set; }
    }

    public class DayOfWeekInfo
    {
        public DateTime Date { get; set; }
        public string DayName { get; set; }
        public int DayNumber { get; set; }
        public string Month { get; set; }
        public bool IsToday { get; set; }
    }

    public class TimeSlotInfo
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string DisplayTime { get; set; }
        public bool IsAvailable { get; set; }
    }

    public class AppointmentDetailsViewModel
    {
        public Appointment Appointment { get; set; }
        public List<Appointment> PreviousAppointments { get; set; }
        public bool CanEdit { get; set; }
    }

    public class PatientStats
    {
        public int TotalVisits { get; set; }
        public DateTime LastVisit { get; set; }
        public int TotalPrescriptions { get; set; }
    }

    public class PatientMedicalHistoryViewModel
    {
        public Patient Patient { get; set; }
        public List<Appointment> Appointments { get; set; }
        public List<MedicalDetail> Allergies { get; set; }
        public List<MedicalDetail> ChronicConditions { get; set; }
    }

    public class CreatePrescriptionViewModel
    {
        public int AppointmentId { get; set; }
        public string PatientName { get; set; }
        public DateTime AppointmentDate { get; set; }
        public List<Medication> Medications { get; set; }
        public List<PrescribedMedicationViewModel> PrescribedMedications { get; set; }
    }

    public class PrescribedMedicationViewModel
    {
        public int MedicationId { get; set; }
        public string Dosage { get; set; }
        public string Frequency { get; set; }
    }

    public class DoctorProfileViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string NationalId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public string ProfileImage { get; set; }
        public int SpecialtyId { get; set; }
        public string SpecialtyName { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime HireDate { get; set; }
        public decimal HourRate { get; set; }
        public int Experience { get; set; }
        public List<Specialty> Specialties { get; set; }
    }
}