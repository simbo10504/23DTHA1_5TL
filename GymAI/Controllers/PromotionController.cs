using Microsoft.AspNetCore.Mvc;

namespace GymAI.Controllers
{
    public class PromotionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}