using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Dtos
{
    public class UserProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Address { get; set; }
        public string MobileNo { get; set; }
        public string? EmailId { get; set; }
        public string Occuption { get; set; }
        public GenderEnum Gender { get; set; }
 
    }
}
