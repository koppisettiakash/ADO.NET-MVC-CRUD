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

        [Required(ErrorMessage ="Name requried")]
        public string Name { get; set; }

        [Required(ErrorMessage ="City is requried")]
        public string City { get; set; }

        [Required(ErrorMessage ="Address is requried")]
        public string Address { get; set; }
    }

    public class LoginModel
    {
        [Required(ErrorMessage = "User name is requried")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Password is Requried")]
        public string Password { get; set; }
    }

    public class RegisterModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression(@"(\w+@[a-zA-Z_]+?\.[a-zA-Z]{2,6})", ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"([6-9][0-9]{9})", ErrorMessage = "Invaild Mobile Number")]
        public long Phone { get; set; }
    }
}