using Microsoft.AspNetCore.Mvc;

namespace WebFileServer.Controllers
{
    public class ClientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
