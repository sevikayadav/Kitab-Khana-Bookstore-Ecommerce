using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class Order
    {
        [Key]
        public Int64 OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        [ForeignKey("User")]
        public Int64 UserId { get; set; }
        public virtual User User { get; set; }
        public bool IsPaid{ get; set; }
        public  virtual List<OrderDet> OrdersDets { get; set; }
        public virtual List<OrderDispatch> OrderDispatches{ get; set; }
        public virtual List<OrderPayment> OrderPayments{ get; set; }

        public Order()
        {
            OrdersDets = new List<OrderDet>();
            OrderPayments = new List<OrderPayment>();
        }
        

    }
}
