using Microsoft.AspNetCore.Mvc;

namespace WebFileServer.Controllers
{
    public class DocsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
