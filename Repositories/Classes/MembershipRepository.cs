using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;
using Microsoft.EntityFrameworkCore;
using MVCAssignment.Models;
using MVCAssignment.Repositories.interfaces;

namespace MVCAssignment.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        public GymDbContext _context { get; set; }

        public MembershipRepository(GymDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct)
        {
            try
            {
                return await _context.Memberships.AnyAsync(predicate, ct);
            }
            catch (Exception err)
            {
                Console.WriteLine(err);
                return false;
            }
        }
    }
}