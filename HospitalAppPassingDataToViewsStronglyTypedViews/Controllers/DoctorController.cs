using HospitalAppPassingDataToViewsStronglyTypedViews.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalAppPassingDataToViewsStronglyTypedViews.Controllers
{
    public class DoctorController : Controller
    {
        private readonly HospitalContext _context;
        public DoctorController(HospitalContext context) => _context = context;

        // Shows list of doctors
        public async Task<IActionResult> Index()
        {
                                                            // Example of ViewBag usage (page title) 
            ViewBag.PageTitle = "Available Doctors";
            ViewBag.SubTitle = "Select a doctor to book an appointment";

            var doctors = await _context.Doctors.ToListAsync();
            return View(doctors);                                       // strongly typed IEnumerable<Doctor>
        }

        // Doctor details (simple)
        public async Task<IActionResult> Details(int id)
        {
            var d = await _context.Doctors.FindAsync(id);
            if (d == null) return NotFound();
            return View(d);
        }
    }


}




