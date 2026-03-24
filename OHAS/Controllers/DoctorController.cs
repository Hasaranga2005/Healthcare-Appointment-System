using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OHAS.Data;
using System;
using System.Linq;

namespace OHAS.Controllers
{
    public class DoctorController : Controller
    {
        private readonly ApplicationDbContext _db;

        public DoctorController(ApplicationDbContext db)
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

            var doctor = _db.Doctors.FirstOrDefault(d => d.UserId == user.UserId);
            if (doctor == null)
                return Content("⚠️ No matching doctor record found.");

            var appointments = _db.Appointments
                                  .Where(a => a.DoctorId == doctor.DoctorId)
                                  .Include(a => a.Patient)   
                                  .ToList();

            ViewBag.DoctorName = doctor.FirstName + " " + doctor.LastName;
            ViewBag.UpcomingCount = appointments.Count(a => a.AppointmentDateTime >= DateTime.Now);

            return View(appointments);
        }

        public IActionResult Patients()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Content("⚠️ User not found.");

            var doctor = _db.Doctors.FirstOrDefault(d => d.UserId == user.UserId);
            if (doctor == null)
                return Content("⚠️ No matching doctor record found.");

            var patients = _db.Appointments
                              .Where(a => a.DoctorId == doctor.DoctorId)
                              .Include(a => a.Patient)
                              .Select(a => a.Patient)
                              .Distinct()
                              .ToList();

            return View(patients); 
        }

        
        public async Task<IActionResult> Appointments()
        {
            int doctorId = 1; 

            var appointments = await _db.Appointments
                .Include(a => a.Patient) // bring patient details
                .Include(a => a.Doctor)  // bring doctor details
                .Where(a => a.DoctorId == doctorId)
                .OrderByDescending(a => a.AppointmentDateTime)
                .ToListAsync();

            return View(appointments);
        }
        public async Task<IActionResult> Prescriptions()
        {
            int doctorId = 1;

            var prescriptions = await _db.Prescriptions
                .Include(p => p.Patient)
                .Include(p => p.Doctor)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(prescriptions);
        }
        public async Task<IActionResult> Notes()
        {
            int doctorId = 1;

            var notes = await _db.ConsultationNotes
                .Where(n => n.DoctorId == doctorId)
                .Include(n => n.Patient)
                .Include(n => n.Doctor)
                .Include(n => n.Appointment)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return View(notes);
        }
        public async Task<IActionResult> Analytics()
        {
            int doctorId = 1; 
            var totalPatients = await _db.Appointments
                                         .Where(a => a.DoctorId == doctorId)
                                         .Select(a => a.PatientId)
                                         .Distinct()
                                         .CountAsync();

            var totalAppointments = await _db.Appointments
                                             .Where(a => a.DoctorId == doctorId)
                                             .CountAsync();

            var totalPrescriptions = await _db.Prescriptions
                                              .Where(p => p.DoctorId == doctorId)
                                              .CountAsync();

            var totalFollowUps = await _db.ConsultationNotes
                                          .Where(n => n.DoctorId == doctorId && !string.IsNullOrEmpty(n.FollowUp))
                                          .CountAsync();

            var appointmentTrend = await _db.Appointments
                                            .Where(a => a.DoctorId == doctorId && a.AppointmentDateTime >= DateTime.Now.AddDays(-7))
                                            .GroupBy(a => a.AppointmentDateTime.Date)
                                            .Select(g => new { Date = g.Key, Count = g.Count() })
                                            .OrderBy(g => g.Date)
                                            .ToListAsync();

            var genderDistribution = await _db.Appointments
                                              .Where(a => a.DoctorId == doctorId)
                                              .Include(a => a.Patient)
                                              .GroupBy(a => a.Patient.Gender)
                                              .Select(g => new { Gender = g.Key, Count = g.Count() })
                                              .ToListAsync();

            var recentActivity = await _db.Appointments
                                          .Where(a => a.DoctorId == doctorId)
                                          .Include(a => a.Patient)
                                          .OrderByDescending(a => a.AppointmentDateTime)
                                          .Take(5)
                                          .ToListAsync();

            ViewBag.TotalPatients = totalPatients;
            ViewBag.TotalAppointments = totalAppointments;
            ViewBag.TotalPrescriptions = totalPrescriptions;
            ViewBag.TotalFollowUps = totalFollowUps;
            ViewBag.AppointmentTrend = appointmentTrend;
            ViewBag.GenderDistribution = genderDistribution;
            ViewBag.RecentActivity = recentActivity;

            return View();
        }
        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var user = _db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
                return Content("⚠️ User not found.");

            var doctor = _db.Doctors
                            .Include(d => d.User) 
                            .FirstOrDefault(d => d.UserId == user.UserId);

            if (doctor == null)
                return Content("⚠️ No matching doctor record found.");

            return View(doctor);
        }

    }
}
