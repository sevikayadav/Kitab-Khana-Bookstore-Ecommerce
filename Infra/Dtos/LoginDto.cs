using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class LoginDto
    {
        [Required(ErrorMessage ="EmailId Required")]
        [EmailAddress(ErrorMessage ="Invalid EmailId or Password!")]
        public string EmailId { get; set; }
        [Required(ErrorMessage ="Password Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
