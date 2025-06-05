using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TicketTracker.Context;
using TicketTracker.Models;

namespace TicketTracker.Controllers
{
    public class TicketTrackController : Controller
    {
        private readonly TicketDbContext _context;

        public TicketTrackController(TicketDbContext context) {
            _context = context;
        }
        public IActionResult HomePage()
        {
            return View();
        }

        public  IActionResult AddUser() {
            
            var roles = _context.UserRoles
    .Select(r => new SelectListItem
    {
        Value = r.Id.ToString(), // or RoleId if that's the primary key
        Text = r.Role        // change to your actual role name property
    })
    .ToList();

            ViewBag.RoleList = roles;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(UserDetails model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // return the form with validation messages
            }
            else
            {
                await _context.AddAsync(model);
                await _context.SaveChangesAsync();
                return View();
            }

         
        }

        [HttpGet]
        public IActionResult AddRoles()
        {

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddRoles(UserRoles model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // return the form with validation messages
            }
            else
            {
               await _context.AddAsync(model);
               await _context.SaveChangesAsync();
                return View();
            }
          
        }

        [HttpGet]
        public IActionResult ViewUsers()
        {
            var data = _context.UserDetails.ToList();
            return View(data);
        }
    }
}
