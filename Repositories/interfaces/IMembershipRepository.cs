using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using MVCAssignment.Models;

namespace MVCAssignment.Repositories.interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicate, CancellationToken ct);
    }
}