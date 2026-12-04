using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAssignment.Models;
using MVCAssignment.Repositories.interfaces;
using MVCAssignment.ViewModels;

namespace MVCAssignment.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        public GymDbContext _context { get; set; }
        public PlanRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<Plan> getplanById(int id, CancellationToken ct = default)
        {
            return await _context.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}