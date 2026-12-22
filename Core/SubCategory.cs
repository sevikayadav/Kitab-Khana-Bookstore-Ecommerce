using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class SubCategory
    {
        public Int64 SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        public Int64 MainCategoryId { get; set; }
        public virtual MainCategory MainCategory { get; set; }
        public virtual List<Book> Books { get; set; }

    }
}
