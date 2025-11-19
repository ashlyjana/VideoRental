using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VideoRental.Data;

namespace VideoRental.Controllers
{
    public class CustomersInfoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomersInfoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CustomersInfoes
        public async Task<IActionResult> Index()
        {
            return View(await _context.CustomersInfo.ToListAsync());
        }

        // GET: CustomersInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customersInfo = await _context.CustomersInfo
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customersInfo == null)
            {
                return NotFound();
            }

            return View(customersInfo);
        }

        // GET: CustomersInfoes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomersInfoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CostumerName,Address,Email,PhoneNumber")] CustomersInfo customersInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customersInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customersInfo);
        }

        // GET: CustomersInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customersInfo = await _context.CustomersInfo.FindAsync(id);
            if (customersInfo == null)
            {
                return NotFound();
            }
            return View(customersInfo);
        }

        // POST: CustomersInfoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CostumerName,Address,Email,PhoneNumber")] CustomersInfo customersInfo)
        {
            if (id != customersInfo.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customersInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomersInfoExists(customersInfo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customersInfo);
        }

        // GET: CustomersInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customersInfo = await _context.CustomersInfo
                .FirstOrDefaultAsync(m => m.Id == id);
            if (customersInfo == null)
            {
                return NotFound();
            }

            return View(customersInfo);
        }

        // POST: CustomersInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customersInfo = await _context.CustomersInfo.FindAsync(id);
            if (customersInfo != null)
            {
                _context.CustomersInfo.Remove(customersInfo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomersInfoExists(int id)
        {
            return _context.CustomersInfo.Any(e => e.Id == id);
        }
    }
}
