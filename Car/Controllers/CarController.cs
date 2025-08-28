using Microsoft.AspNetCore.Mvc;

namespace Car.Controllers
{
    public class CarController : Controller
    {
        public IActionResult List()
        {
            return View();
        }
        public IActionResult Details()
        {
            return View();
        }
    }
}
