using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace WebApplication20.Models
{
    public class EmpModel
    {
        [Required]
        [Display(Name ="ID")]
        public int EmpId { get; set; }

        [Required(ErrorMessage ="Name is requried")]
        [StringLength(20)]
        public string Name { get; set; }

        [Required]
        public string City { get; set; }

        [Required]
        public string Address { get; set; }

    } 
}