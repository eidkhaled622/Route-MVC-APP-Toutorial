using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAssignment.Entites;

namespace MVCAssignment.Models
{
    public class Member : GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> Memberships { get; set; } = default!;

    }
}