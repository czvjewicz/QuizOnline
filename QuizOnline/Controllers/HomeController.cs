using Microsoft.AspNetCore.Mvc;

namespace QuizOnlineMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View(); // stworzysz póŸniej Login.cshtml
        }

        public IActionResult Register()
        {
            return View(); // stworzysz póŸniej Register.cshtml
        }

        public IActionResult Learn()
        {
            return View(); // strona do nauki pytañ
        }

        public IActionResult Statistics()
        {
            // Tutaj w przysz³oœci mo¿esz dodaæ logikê liczenia statystyk quizów
            return View();
        }
    }
}