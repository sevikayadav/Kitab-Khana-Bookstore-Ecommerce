using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Cart
    {
        [Key]
        public Int64 CartId { get; set; }
        public DateTime AddedDate { get; set; }
        [ForeignKey("User")]
        public Int64 UserId { get; set; }
        public virtual User User { get; set; }
        [ForeignKey("Book")]
        public Int64 BookId { get; set; }
        public virtual Book Book { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }



    }
}
