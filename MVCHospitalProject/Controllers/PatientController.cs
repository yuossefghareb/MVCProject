using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViewModel.Appointment;

namespace MVCHospitalProject.Controllers
{
    [Authorize(Roles = "Patient")]
        public class PatientController : Controller
        {
            private readonly HopspitalSystemDBContext _context;
            private readonly UserManager<ApplicationUser> _userManager;

            public PatientController(HopspitalSystemDBContext context, UserManager<ApplicationUser> userManager)
            {
                _context = context;
                _userManager = userManager;
            }

        public IActionResult Dashboard()
            {
                return View();
        }   

        // GET: Patient/BookAppointment
        [HttpGet]
            public async Task<IActionResult> BookAppointment()
            {
                var model = new BookAppointmentViewModel
                {
                  //  Specialties = await _context.Specialties.ToListAsync(),
                    Specialties = await _context.Specialties.Where(s => s.Doctors.Any()).ToListAsync()
                };

                return View(model);
            }

        // POST: Patient/BookAppointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(int? scheduleId)
        {
            try
            {
                // التحقق من وجود ScheduleId
                if (!scheduleId.HasValue || scheduleId.Value <= 0)
                {
                    TempData["ErrorMessage"] = "Please select a time slot.";
                    return RedirectToAction("BookAppointment");
                }

                // Get current patient
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                var patient = await _context.Patients
                    .FirstOrDefaultAsync(p => p.UserId == user.Id && !p.IsDeleted);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient record not found.";
                    return RedirectToAction("Dashboard");
                }

                // Get the schedule
                var schedule = await _context.DoctorSchedules
                    .Include(s => s.Doctor)
                        .ThenInclude(d => d.User)
                    .Include(s => s.Doctor)
                        .ThenInclude(d => d.Specialty)
                    .FirstOrDefaultAsync(s => s.ID == scheduleId.Value && !s.IsDeleted);

                if (schedule == null)
                {
                    TempData["ErrorMessage"] = "Time slot not found.";
                    return RedirectToAction("BookAppointment");
                }

                if (schedule.IsBooked)
                {
                    TempData["ErrorMessage"] = "This time slot is no longer available.";
                    return RedirectToAction("BookAppointment");
                }

                if (schedule.StartTime <= DateTime.Now)
                {
                    TempData["ErrorMessage"] = "Cannot book appointment for past time.";
                    return RedirectToAction("BookAppointment");
                }

                // Check for duplicate appointment
                var existingAppointment = await _context.Appointments
                    .AnyAsync(a => a.PatientID == patient.Id &&
                                  a.ScheduleId == schedule.ID &&
                                  !a.IsDeleted);

                if (existingAppointment)
                {
                    TempData["ErrorMessage"] = "You already have an appointment at this time.";
                    return RedirectToAction("BookAppointment");
                }

               
                var appointment = new Appointment
                {
                    PatientID = patient.Id,
                    ScheduleId = schedule.ID,
                    status = Status.Scheduled,
                    CancellationReason=string.Empty,
                   
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    LastModified = DateTime.Now,
                    Version = Guid.NewGuid().ToByteArray() // أو new byte[16] إذا كان Guid
                };

                // Mark schedule as booked
                schedule.IsBooked = true;
                schedule.LastModified = DateTime.Now;

                // ✅ استخدام transaction
                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    _context.Appointments.Add(appointment);
                    _context.DoctorSchedules.Update(schedule);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (DbUpdateException ex)
                {
                    await transaction.RollbackAsync();
                    var innerMessage = ex.InnerException?.Message ?? ex.Message;
                    TempData["ErrorMessage"] = $"Database error: {innerMessage}";
                    return RedirectToAction("BookAppointment");
                }

                TempData["SuccessMessage"] = $"Appointment booked successfully with Dr. {schedule.Doctor.User.FullName} on {schedule.StartTime:dddd, MMMM dd, yyyy} at {schedule.StartTime:hh:mm tt}";

                return RedirectToAction("MyAppointments");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred: {ex.Message}";
                return RedirectToAction("BookAppointment");
            }
        }

        // AJAX: Get Doctors by Specialty
        [HttpGet]
            public async Task<IActionResult> GetDoctorsBySpecialty(int specialtyId)
            {
                var doctors = await _context.Doctors
                    .Include(d => d.User)
                    .Include(d => d.Specialty)
                    .Where(d => d.SpecialtyID == specialtyId)
                    .Select(d => new DoctorViewModel
                    {
                        Id = d.Id,
                        FullName = d.User.FullName,
                        Specialty = d.Specialty.Name,
                        ProfileImage = d.User.ProfileImage ?? "/images/default-avatar.png",
                        HourRate = (decimal)d.HourRate,
                        Experience = DateTime.Now.Year - d.HireDate.Year,
                      
                    })
                    .ToListAsync();

                return Json(doctors);
            }

            // AJAX: Get Available Time Slots
            [HttpGet]
            public async Task<IActionResult> GetAvailableTimeSlots(int doctorId, DateTime date)
            {
                // Get doctor's schedule for the selected date
                var startOfDay = date.Date;
                var endOfDay = date.Date.AddDays(1);

                var bookedSchedules = await _context.Appointments
                    .Where(a => a.DoctorSchedule.DoctorID == doctorId &&
                               a.DoctorSchedule.StartTime.Date == date.Date &&
                               a.status == Status.Scheduled)
                    .Select(a => a.ScheduleId)
                    .ToListAsync();

                var availableSlots = await _context.DoctorSchedules
                    .Where(s => s.DoctorID == doctorId &&
                               s.StartTime >= startOfDay &&
                               s.StartTime < endOfDay &&
                               !s.IsBooked &&
                               !bookedSchedules.Contains(s.ID))
                    .Select(s => new TimeSlotViewModel
                    {
                        ScheduleId = s.ID,
                        StartTime = s.StartTime,
                        EndTime = s.EndTime,
                        DisplayTime = s.StartTime.ToString("hh:mm tt") + " - " + s.EndTime.ToString("hh:mm tt"),
                        IsAvailable = true
                    })
                    .OrderBy(s => s.StartTime)
                    .ToListAsync();

                return Json(availableSlots);
            }

        
        // GET: Patient/MyAppointments
        public async Task<IActionResult> MyAppointments()
            {
                var user = await _userManager.GetUserAsync(User);
                var patient = await _context.Patients.FirstOrDefaultAsync(p => p.UserId == user.Id);

                if (patient == null)
                {
                    return View(new List<Appointment>());
                }

                var appointments = await _context.Appointments
                    .Include(a => a.DoctorSchedule)
                        .ThenInclude(s => s.Doctor)
                            .ThenInclude(d => d.User)
                    .Include(a => a.DoctorSchedule)
                        .ThenInclude(s => s.Doctor)
                            .ThenInclude(d => d.Specialty)
                    .Where(a => a.PatientID == patient.Id)
                    .OrderByDescending(a => a.DoctorSchedule.StartTime)
                    .ToListAsync();

                return View(appointments);
            }

            // POST: Patient/CancelAppointment
            [HttpPost]
            public async Task<IActionResult> CancelAppointment(int id, string reason)
            {
                var appointment = await _context.Appointments
                    .Include(a => a.DoctorSchedule)
                    .FirstOrDefaultAsync(a => a.ID == id);

                if (appointment == null)
                {
                    return Json(new { success = false, message = "Appointment not found" });
                }

                // Check if appointment can be cancelled (at least 2 hours before)
                if (appointment.DoctorSchedule.StartTime < DateTime.Now.AddHours(2))
                {
                    return Json(new { success = false, message = "Cannot cancel appointment less than 2 hours before appointment time" });
                }

                appointment.status = Status.Cancelled;
                appointment.CancellationReason = reason;
                appointment.DoctorSchedule.IsBooked = false;
                appointment.LastModified = DateTime.Now;

                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Appointment cancelled successfully" });
            }
        }

    
}
