using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class RegistrationDto
    {
        [Required(ErrorMessage="First Name Is Required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage="Last Name Is Required")]
        public string LastName { get; set; }
        //[Required(ErrorMessage = "Address Is Required")]
        //public string Address { get; set; }
        [Required(ErrorMessage = "Email Id Required")]
        public string EmailId { get; set; }
        [Required(ErrorMessage = "Mobile Number Is Required")]
        public string MobileNo { get; set; }
        //[Required(ErrorMessage = "Occupation  Required")]
        //public string Occupation { get; set; }
        //public GenderEnum GenderEnum { get; set; }
        [Required(ErrorMessage = "Password Is Required")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Confirm Password Is Required")]
        [Compare("Password", ErrorMessage = "Password and Confirm Password Must Be Same")]
        public string ConfirmPassword { get; set; }
    }
}
