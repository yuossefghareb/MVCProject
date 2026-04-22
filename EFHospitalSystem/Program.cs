
using EFHospitalSystem.Context;
using EFHospitalSystem.Entities;


static void Main(string[] args)
{

}

    //using var transaction = dbContext.Database.BeginTransaction();

//int appointmentId = 1; // ID of the appointment to cancel
//string reason = "Patient requested cancellation";

//try
//{
//    var appointment = dbContext.Appointments
//        .First(a => a.ID == appointmentId);

//    appointment.status = Status.Cancelled;
//    appointment.CancellationReason = reason;

//    var schedule = dbContext.DoctorSchedules
//        .First(s => s.ID == appointment.ScheduleId);

//    schedule.IsBooked = false;

//    dbContext.SaveChanges();

//    transaction.Commit();
//}
//catch
//{
//    transaction.Rollback();
//    throw;
//}
