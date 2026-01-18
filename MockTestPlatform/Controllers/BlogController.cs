using Microsoft.AspNetCore.Mvc;

namespace MockTestPlatform.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
