using Hospital.Data;
using Hospital.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hospital.Controllers
{
    public class HomeController : Controller
    {
        private readonly HospitalContext _context;

        public HomeController(HospitalContext context)
        {
            _context = context;
        }



        public IActionResult Index()
        {
            return View();
        }


        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult Welcome()
        {
            return View();
        }

        public IActionResult Confirmation()
        {
            return View();
        }

        public IActionResult DoctorsList()
        {
            var doctors = _context.Doctors.ToList();

            foreach (var doctor in doctors)
            {
                if (!string.IsNullOrEmpty(doctor.ImageFileName) && !doctor.ImageFileName.StartsWith("http"))
                {
                    doctor.ImageFileName = "/images/doctors/" + doctor.ImageFileName;
                }
            }

            return View(doctors);
        }

    }




}