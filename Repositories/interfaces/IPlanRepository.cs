using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using MVCAssignment.Models;
using MVCAssignment.ViewModels;

namespace MVCAssignment.Repositories.interfaces
{
    public interface IPlanRepository
    {
        Task<Plan> getplanById(int id, CancellationToken ct);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}