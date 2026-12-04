using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Update.Internal;
using Microsoft.Extensions.Logging;
using MVCAssignment.Repositories.interfaces;
using MVCAssignment.ViewModels;

namespace MVCAssignment.Controllers
{
    // [Route("[controller]")]
    public class PlanController : Controller
    {
        private readonly ILogger<PlanController> _logger;
        private GymDbContext _context { get; set; }
        private IPlanRepository _planRepo { get; set; }
        private IMembershipRepository _MembershipRepo { get; set; }

        public PlanController(ILogger<PlanController> logger, IPlanRepository PlanRepo, IMembershipRepository MembershipRepo, GymDbContext context)
        {
            _logger = logger;
            _planRepo = PlanRepo;
            _MembershipRepo = MembershipRepo;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var plans = await _context.Plans.ToListAsync();
            return View(plans);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepo.getplanById(id, ct);
            if (plan == null || !plan.isActive)
            {
                return RedirectToAction(nameof(Index));
            }
            if (await _MembershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct))
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new UpdatedDataModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdatedDataModel updatedData, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updatedData);
            }
            var plan = await _planRepo.getplanById(id, ct);
            if (plan == null)
                return RedirectToAction(nameof(Index));

            if (await _MembershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct))
                return RedirectToAction(nameof(Index));

            plan.Name = updatedData.Name;
            plan.Description = updatedData.Description;
            plan.Price = updatedData.Price;
            plan.DurationDays = updatedData.DurationDays;
            await _planRepo.UpdateAsync(ct);

            return RedirectToAction(nameof(Index));
        }
    }
}