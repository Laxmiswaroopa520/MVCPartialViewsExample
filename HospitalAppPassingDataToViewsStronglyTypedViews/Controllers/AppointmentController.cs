using HospitalAppPassingDataToViewsStronglyTypedViews.Data;
using HospitalAppPassingDataToViewsStronglyTypedViews.Models;
using HospitalAppPassingDataToViewsStronglyTypedViews.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppPassingDataToViewsStronglyTypedViews.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly HospitalContext _context;
        public AppointmentController(HospitalContext context)
        {
            _context = context;
        }

        // GET: Book (shows form)
        public IActionResult Book()
        {
            // Ensure Doctors list is never null
            var doctorsList = _context.Doctors
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = $"{d.Name ?? "Unknown"} ({d.Specialization ?? "General"})"
                })
                .ToList();

            var vm = new BookAppointmentViewModel
            {
                PatientName = string.Empty,
                Date = DateTime.Today,
                Doctors = doctorsList
            };

            ViewData["HospitalName"] = "CityCare Multi-Specialty Hospital";

            return View(vm);
        }

        // POST: Book (handles form submit)                 // it handles after submit book (post method) your appointment has been booked successfully.
        [HttpPost]                                           //It receives the form values in model (PatientName, DoctorId, Date).
        [ValidateAntiForgeryToken]
        public IActionResult Book(BookAppointmentViewModel model)
        {
            // Refill Doctors dropdown if validation fails
            if (!ModelState.IsValid)                    //If required fields are missing (like PatientName or DoctorId),The page must be reloaded.,But the dropdown must be rebuilt..
            {
                model.Doctors = _context.Doctors
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = $"{d.Name ?? "Unknown"} ({d.Specialization ?? "General"})"
                    })
                    .ToList();

                return View(model);
            }

            // Safety check: DoctorId must be valid         //It ensures the user selected a real doctor.

            var doctorExists = _context.Doctors.Any(d => d.Id == model.DoctorId);
            if (!doctorExists)              // if doctor is invlaid it displays error message
            {
                ModelState.AddModelError("DoctorId", "Please select a valid doctor.");
                model.Doctors = _context.Doctors
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = $"{d.Name ?? "Unknown"} ({d.Specialization ?? "General"})"
                    })
                    .ToList();
                return View(model);
            }

            // Create appointment safely
            var appointment = new Appointment
            {
                PatientName = model.PatientName ?? string.Empty,
                Date = model.Date,
                DoctorId = model.DoctorId
            };

            try
            {
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                // Show error instead of unhandled exception
                ModelState.AddModelError(string.Empty, $"Error saving appointment: {ex.Message}");
                model.Doctors = _context.Doctors
                    .Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = $"{d.Name ?? "Unknown"} ({d.Specialization ?? "General"})"
                    })
                    .ToList();
                return View(model);
            }

            TempData["Booked"] = "Your appointment has been booked successfully!";
            return RedirectToAction(nameof(History));       // redirect to history page    after submission it will call history page 
        }

        // GET: History (list all appointments)
        public async Task<IActionResult> History()
        {
            var appointments = await _context.Appointments
                .Include(a => a.Doctor)         // order by date in descending order
                .OrderByDescending(a => a.Date)
                .ToListAsync();

            var vm = new AppointmentListViewModel
            {
                Appointments = appointments ?? new List<Appointment>(),
                PageTitle = "Your Appointment History"
            };

            return View(vm);
        }
    }
}
