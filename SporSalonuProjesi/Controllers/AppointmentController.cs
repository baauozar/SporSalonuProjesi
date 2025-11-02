using Microsoft.AspNetCore.Mvc;

namespace SporSalonuProjesi.Controllers
{
    public class AppointmentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
