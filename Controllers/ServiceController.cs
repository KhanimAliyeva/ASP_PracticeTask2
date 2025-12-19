using Microsoft.AspNetCore.Mvc;

namespace ASP_PracticeTask2.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
