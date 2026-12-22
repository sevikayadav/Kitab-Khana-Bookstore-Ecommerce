using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
   public class Book
    {
        public Int64 BookId { get; set; }
        public string BookTitle { get; set; }
        public Int64 AuthorId { get; set; }
        public virtual Author Author { get; set; }
        public string desc { get; set; }
        public string FilePath { get; set; }

        [NotMapped]
        public IFormFile  File { get; set; }
        public decimal Price { get; set; }
        public Int64 SubCategoryId { get; set; }
        public virtual SubCategory SubCategory { get; set; }
        public virtual List<Cart> Carts { get; set; }
        public virtual List<OrderDet> OrdersDets { get; set; }


    }
}
