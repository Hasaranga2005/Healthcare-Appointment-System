using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OHAS.Data;
using OHAS.Models;
using System.Linq;

namespace OHAS.Controllers
{
    public class PatientController : Controller
    {
        private readonly ApplicationDbContext _db;

        public PatientController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Dashboard()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Content("⚠️ User not found.");

            var patient = _db.Patients.FirstOrDefault(p => p.UserId == user.UserId);
            if (patient == null)
                return Content("⚠️ No matching patient record found.");

            var appointments = _db.Appointments
                                  .Where(a => a.PatientId == patient.PatientId)
                                  .Include(a => a.Doctor)                  // load doctor
                                  .ThenInclude(d => d.Specialty)           // load doctor specialty if needed
                                  .ToList();

            ViewBag.PatientName = patient.FirstName + " " + patient.LastName;
            ViewBag.UpcomingCount = appointments.Count(a => a.AppointmentDateTime >= DateTime.Now);

            return View(appointments);
        }
        public IActionResult FindDoctor()
        {
            return View();
        }

        public IActionResult Payments()
        {
            return View();
        }
        public IActionResult Search()
        {
            var doctors = _db.Doctors.ToList();
            return View(doctors);
        }
        public IActionResult Feedback()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Book(int doctorId)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Content("⚠️ User not found.");

            var patient = _db.Patients.FirstOrDefault(p => p.UserId == user.UserId);
            if (patient == null)
                return Content("⚠️ No matching patient record found.");

            var doctor = _db.Doctors.Find(doctorId);
            if (doctor == null)
                return Content("⚠️ Doctor not found.");

            var appt = new Appointment
            {
                DoctorId = doctorId,
                PatientId = patient.PatientId,
                AppointmentDateTime = System.DateTime.Now.AddDays(1),
                Status = "Pending"
            };

            _db.Appointments.Add(appt);
            _db.SaveChanges();

            return RedirectToAction("Dashboard");
        }

        public IActionResult Appointments()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Content("⚠️ User not found.");

            var patient = _db.Patients.FirstOrDefault(p => p.UserId == user.UserId);
            if (patient == null)
                return Content("⚠️ No matching patient record found.");

            var appointments = _db.Appointments
                                  .Where(a => a.PatientId == patient.PatientId)
                                  .ToList();

            return View(appointments);
        }
    }
}
