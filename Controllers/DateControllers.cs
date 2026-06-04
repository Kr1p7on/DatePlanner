using Microsoft.AspNetCore.Mvc;

namespace DatePlanner.Controllers
{
    public class DateController : Controller
    {
        [HttpGet]
        public IActionResult Plan()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Plan(DateTime dateAvailable, string dateIdea, string foodChoice)
        {
            TempData["DateAvailable"] = dateAvailable.ToString("yyyy-MM-dd");
            TempData["DateIdea"] = dateIdea;
            TempData["FoodChoice"] = foodChoice;

            return RedirectToAction("Result");
        }

        public IActionResult Result()
        {
            return View();
        }
    }
}