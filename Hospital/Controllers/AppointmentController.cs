using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Hospital.Data;
using Hospital.Models;
using Hospital.ViewModels;

namespace Hospital.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly HospitalContext _context;

        public AppointmentController(HospitalContext context)
        {
            _context = context;
        }

       
        public IActionResult Book(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null)
            {
                return NotFound();
            }

            var availableDates = Enumerable.Range(0, 14)
                .Select(offset => DateTime.Today.AddDays(offset))
                .Where(d => d.DayOfWeek >= DayOfWeek.Sunday && d.DayOfWeek <= DayOfWeek.Thursday)
                .ToList();

            var allTimes = Enumerable.Range(8, 9)
                .SelectMany(h => new[] { $"{h}:00", $"{h}:30" })
                .ToList();

            var bookedSlots = _context.Appointments
                .Where(a => a.DoctorId == id)
                .Select(a => new { a.AppointmentDate, a.AppointmentTime })
                .ToList();

            var availableTimes = allTimes
                .Where(t => !bookedSlots.Any(b => b.AppointmentDate == DateTime.Today && b.AppointmentTime == t))
                .ToList();

            var viewModel = new AppointmentViewModel
            {
                DoctorId = doctor.Id,
                DoctorName = doctor.Name,
                AvailableDates = availableDates,
                AvailableTimes = availableTimes
            };

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult ConfirmBooking(Appointment model)
        {
            if (ModelState.IsValid)
            {
                _context.Appointments.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Done";
                return RedirectToAction("Confirmation");
            }

            return View("Book", model.DoctorId);
        }

        public IActionResult Confirmation()
        {
            return View();
        }

        public IActionResult AllBookings()
        {
            var bookings = _context.Appointments
                .Include(a => a.Doctor)
                .ToList();

            return View(bookings);
        }
    }
}