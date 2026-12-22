using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class EditProfileDto
    {
        public string? StoreName { get; set; }
        public string Address { get; set; }
        public string? EmailId { get; set;}
        public string MobileNo { get; set; }
        public string WebsiteUrl { get; set; }
        public string? Password { get; set; }

    }
}
