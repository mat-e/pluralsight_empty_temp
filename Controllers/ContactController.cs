using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using pluralsight_empty_temp.Models;

namespace pluralsight_empty_temp.Controllers
{
    public class ContactController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(Contact model)
        {
            if (!ModelState.IsValid) {
                return View(model);
            }
            StaticContactData.Add(model);
            TempData["ContactSuccess"] = "Thanks for your messgae";
            return RedirectToAction(nameof(Thanks));
        }
        [HttpGet]
        public IActionResult Thanks()
        {
            return View();
        }
    }
}
