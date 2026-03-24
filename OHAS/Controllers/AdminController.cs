using Microsoft.AspNetCore.Mvc;

namespace OHAS.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult ManageDoctors()
        {
            return View();
        }

        public IActionResult ManagePatients()
        {
            return View();
        }

        public IActionResult ManageAppointments()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult AdminAnalytics()
        {
            return View();
        }

        public IActionResult Profile()
        {
            var dummyDoctor = new OHAS.Models.Doctor
            {
                FirstName = "John",
                LastName = "Doe",
                User = new OHAS.Models.User
                {
                    Email = "john.doe@example.com"
                }
            };

            return View(dummyDoctor);
        }

        public IActionResult Billing()
        {
            return View();
        }
    }
}
