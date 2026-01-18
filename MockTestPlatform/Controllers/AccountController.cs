using Microsoft.AspNetCore.Mvc;

namespace MockTestPlatform.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
