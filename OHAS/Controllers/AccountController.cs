using Microsoft.AspNetCore.Mvc;
using OHAS.Data;
using OHAS.Models;

namespace OHAS.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AccountController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);
            if (user == null)
            {
                ViewBag.Error = "Invalid login credentials!";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);

            if (user.Role == "Admin") return RedirectToAction("Dashboard", "Admin");
            if (user.Role == "Doctor") return RedirectToAction("Dashboard", "Doctor");
            if (user.Role == "Patient") return RedirectToAction("Dashboard", "Patient");

            return View();
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                _db.Users.Add(model);
                _db.SaveChanges();

                if (model.Role == "Admin") return RedirectToAction("Dashboard", "Admin");
                if (model.Role == "Doctor") return RedirectToAction("Dashboard", "Doctor");
                if (model.Role == "Patient") return RedirectToAction("Dashboard", "Patient");

                return RedirectToAction("Login");
            }
            return View(model);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login", "Account");
        }

    }
}
