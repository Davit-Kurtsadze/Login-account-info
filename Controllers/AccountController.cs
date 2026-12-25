using Microsoft.AspNetCore.Mvc;
using midterm.Data;
using midterm.Models;

namespace midterm.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(new User());
        }

        [HttpPost]
        public IActionResult Login(User model)
        {
            // ვალიდაცია: Username და Password არ უნდა იყოს ცარიელი
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // მონაცემების გადამოწმება ლოკალურ სიაში
            var user = UserRepository.Find(model.Username!, model.Password!);
            if (user == null)
            {
                ViewBag.LoginError = "ავტორიზაცია არ შესრულდა: Username ან Password არასწორია";
                return View(model);
            }
            // username გადაეცემა ანგარიშის გვერდს
            return RedirectToAction(nameof(Index), new { username = user.Username });
        }

        [HttpGet]
        public IActionResult Index(string? username)
        {
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction(nameof(Login));
            }

            var user = UserRepository.FindByUsername(username);
            if (user == null)
            {
                return RedirectToAction(nameof(Login));
            }

            return View(user);
        }
    }
}