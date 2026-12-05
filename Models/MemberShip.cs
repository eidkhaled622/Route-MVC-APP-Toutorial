using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using MVCAssignment.Entites;

namespace MVCAssignment.Models
{
    public class MemberShip : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public int MemberId { get; set; }
        public int PlanId { get; set; }

        public virtual Member Members { get; set; }
        public virtual Plan Plans { get; set; }

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "Upcoming" :
                                EndDate > DateTime.Now ? "Active" : "Expired";
        [NotMapped]
        public bool isActive => EndDate > DateTime.Now ? true : false;
    }
}