using Microsoft.AspNetCore.Mvc;

namespace TicketTracker.Controllers
{
    public class TicketTrackController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

    }
}
