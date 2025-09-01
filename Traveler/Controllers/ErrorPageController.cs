using Microsoft.AspNetCore.Mvc;

namespace Traveler.Controllers
{
    public class ErrorPageController : Controller
    {
        public IActionResult Error404(int code)
        {
            return View();
        }
    }
}
