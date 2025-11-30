using HospitalAppPassingDataToViewsStronglyTypedViews.Data;     // dynamic content
using Microsoft.AspNetCore.Mvc;
using System.Dynamic;
using Microsoft.EntityFrameworkCore;


namespace HospitalAppPassingDataToViewsStronglyTypedViews.Controllers
{
    public class DashboardController : Controller
    {
        private readonly HospitalContext _context;
        public DashboardController(HospitalContext context) => _context = context;

        // Admin dashboard — demonstrates `dynamic` model usage
        public async Task<IActionResult> Index()
        {
            dynamic info = new ExpandoObject();     // create a dynamic object ..info is like a bag where you can add any property you want.
            info.TotalDoctors = await _context.Doctors.CountAsync();                // runs sql query ::SELECT COUNT(*) FROM Doctors
            info.TotalAppointments = await _context.Appointments.CountAsync();
            info.LatestAppointment = await _context.Appointments
                                            .Include(a => a.Doctor)
                                            .OrderByDescending(a => a.Date)
                                            .FirstOrDefaultAsync();             //Take the most recent appointment

            // Example ViewBag as well
            ViewBag.AdminNote = "Dashboard: live summary";

            return View(info); // @model dynamic in view   calls index.cshtml inside dashboard view
        }
    }
}
