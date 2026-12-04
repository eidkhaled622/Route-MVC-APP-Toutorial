using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAssignment.Entites;
using MVCAssignment.Entites.Enums;

namespace MVCAssignment.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}