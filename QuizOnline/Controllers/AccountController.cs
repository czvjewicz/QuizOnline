using Microsoft.AspNetCore.Mvc;
using QuizOnline.Models;
using QuizOnlineMVC.Models;
using System.Collections.Generic;
using System.Linq;

namespace QuizOnlineMVC.Controllers
{
    public class AccountController : Controller
    {
        // Tymczasowa lista użytkowników
        private static List<User> Users = new List<User>();

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        public IActionResult Register(User model)
        {
            if (ModelState.IsValid)
            {
                // Sprawdź, czy login już istnieje
                if (Users.Any(u => u.Username == model.Username))
                {
                    ViewBag.Message = "Ten login już istnieje!";
                    return View();
                }

                Users.Add(model);

                // Komunikat o udanej rejestracji
                ViewBag.Message = "Rejestracja zakończona sukcesem! Możesz teraz się zalogować.";
                return View();
            }
            return View();
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(User model)
        {
            var user = Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
            if (user != null)
            {
                // Przekierowanie do strony głównej po zalogowaniu
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Message = "Niepoprawny login lub hasło!";
            return View();
        }
    }
}