using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAssignment.Entites;

namespace MVCAssignment.Models
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool isActive { get; set; }
        public ICollection<MemberShip> Memberships { get; set; } = default!;
    }
}