using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace MVCAssignment.ViewModels
{
    public class UpdatedDataModel
    {
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 1000 characters.")]
        public string Description { get; set; }

        [Range(1, 36500, ErrorMessage = "Duration must be between 1 and 36500 days.")]
        public int DurationDays { get; set; }

        [Range(typeof(decimal), "0.01", "10000", ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

    }
}