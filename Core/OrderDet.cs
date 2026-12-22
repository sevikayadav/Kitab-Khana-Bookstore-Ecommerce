using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class OrderDet
    {
        public Int64 OrderDetId { get; set; }
        [ForeignKey("Order")]
        public Int64 OderId { get; set; }
        //public virtual Order Order { get; set; }
        [ForeignKey("Book")]
        public Int64 BookId { get; set; }
        public virtual Book Book { get; set; }
        public int Qty { get; set; }
        public decimal Price { get; set; }
        public virtual Order Order { get; set; }

         

    }
}
