using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class ChangePasswordDto
    {
        [DataType(DataType.Password)]
        [Required(ErrorMessage ="old password required")]
        public string OldPassword { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage ="New Password Required")]
        public string NewPassword { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Confrim Password Required")]
        [Compare("NewPassword",ErrorMessage="New Password and confirm are not same")]
        public string ConfirmPassword { get; set; }
    }
}
