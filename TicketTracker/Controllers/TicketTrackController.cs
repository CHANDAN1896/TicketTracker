using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TicketTracker.Context;
using TicketTracker.Models;

namespace TicketTracker.Controllers
{
    public class TicketTrackController : Controller
    {
        private readonly TicketDbContext _context;
        private readonly IMapper _mapper;
        public TicketTrackController(TicketDbContext context,  IMapper mapper) {
            _context = context;
            _mapper = mapper;
        }
        public IActionResult HomePage()
        {
            return View();
        }

        public  async Task <IActionResult> AddUser(int id) {
            var data = await _context.UserDetails.FindAsync(id);
            var roles = await _context.UserRoles
            .Select(r => new SelectListItem
            {
                Value = r.Id.ToString(), // or RoleId if that's the primary key
                Text = r.Role        // change to your actual role name property
            })
            .ToListAsync();

            ViewBag.RoleList = roles;
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> AddUser(UserDetails model)
       {
            var IsExist = await _context.UserDetails.FindAsync(model.Id);
            if (IsExist != null)
            {
                _mapper.Map(model, IsExist);

                // Update in EF Core
                _context.UserDetails.Update(IsExist);
               
                await _context.SaveChangesAsync();
                return RedirectToAction("ViewUsers");
            }
            else
            {
                if (!ModelState.IsValid)
                {
                    return View(model); // return the form with validation messages
                }
                else
                {
                    await _context.AddAsync(model);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("ViewUsers");
                }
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
                return RedirectToAction("ViewRoles");
            }
          
        }

        [HttpGet]
        public async Task <IActionResult> ViewUsers()
        {
            var data = await _context.UserDetails.ToListAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> ViewRoles()
        {
            var data = await _context.UserRoles.ToListAsync();
            return View(data);
        }

        [HttpGet]
        public async Task<IActionResult> EditUser()
        {
            var data = await _context.UserDetails.ToListAsync();
            return View(data);
        }

    }
}
