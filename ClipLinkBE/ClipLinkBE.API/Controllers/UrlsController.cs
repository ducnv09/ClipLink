using Microsoft.AspNetCore.Mvc;

namespace ClipLinkBE.API.Controllers
{
    public class UrlsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
