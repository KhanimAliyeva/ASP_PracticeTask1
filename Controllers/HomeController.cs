using Microsoft.AspNetCore.Mvc;

namespace ASP_PracticeTask1.Controllers
{
    public class HomeController: Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
