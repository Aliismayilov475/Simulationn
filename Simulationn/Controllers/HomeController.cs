using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace Simulationn.Controllers
{
    public class HomeController : Controller
    {
        

        public IActionResult Index()
        {
            return View();
        }

        
    }
}
