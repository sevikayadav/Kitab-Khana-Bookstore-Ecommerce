using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Author
    {
        public Int64 AuthorId { get; set; }
        public string firstName { get; set; }
        public string LastName { get; set; }
        public string AuthorName
        {
            get
            {
                return firstName + " " + LastName;
            }
        }
        public string EmailId { get; set; }
        public string profiledesc { get; set; }
        public string Education { get; set; }
        public virtual List<Book> Books { get; set; }

    }
}
