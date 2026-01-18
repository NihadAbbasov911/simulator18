using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketTour.DAL;
using TicketTour.Models;

namespace TicketTour.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DesignationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DesignationController(AppDbContext context, IWebHostEnvironment env = null)
        {
            _context = context;
            _env = env;
        }
        public async  Task<IActionResult> Index()
        {

           List<Designation> designations=  await _context.Designations.ToListAsync();
            return View(designations);
        }


        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Designation designation)
        {
            if (!ModelState.IsValid)
            {

                return View(designation);
            }
            if (await _context.Designations.AnyAsync(d => d.Name == designation.Name && d.Id != designation.Id))
            {
                ModelState.AddModelError("Name", "This designation name is already taken");

                return View(designation);
            }
            await _context.Designations.AddAsync(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));


        }
        public async Task<IActionResult> Edit(int id)
        {
            Designation? designation = await _context.Designations.FirstOrDefaultAsync(d => d.Id == id);
            if (designation == null)
            {
                return NotFound();
            }



            return View(designation);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Designation designation)
        {
            if (!ModelState.IsValid)
            {
                return View(designation);
            }

            Designation? dbDesignation = await _context.Designations.FirstOrDefaultAsync(d => d.Id == designation.Id);
            if (dbDesignation == null)
            {
                return NotFound();
            }

            if (await _context.Designations.AnyAsync(d => d.Name == designation.Name && d.Id != dbDesignation.Id))
            {
                ModelState.AddModelError("Name", "This designation name is already taken.");
                return View(designation);
            }

            dbDesignation.Name = designation.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        
        public async Task<IActionResult> Delete(int id)
        {
            Designation? designation = await _context.Designations.FirstOrDefaultAsync(d => d.Id == id);
            if (designation == null)
            {
                return NotFound();
            }
            _context.Designations.Remove(designation);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}


    