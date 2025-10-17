using System;
using System.ComponentModel.DataAnnotations;

namespace Employee.Web.Models
{
    public class LoginModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        //[Required]
        public string CaptchaCode { get; set; }
    }
}