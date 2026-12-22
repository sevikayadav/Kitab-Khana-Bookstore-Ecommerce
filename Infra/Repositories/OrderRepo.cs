using Core;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class OrderRepo : IOrderRepo
    {
        BookContext cntx;
        ICartRepo cartrepo;

        public OrderRepo(BookContext bookContext,ICartRepo CartRepo)
        {
            cntx = bookContext;
            cartrepo = CartRepo;    

        }

        public async Task<List<Order>> DispatchedOrder()
        {
            var res = from t in this.cntx.Orders
                      join t1 in this.cntx.OrderDispatches
                      on t.OrderId equals t1.OrderId
                      select t;
            return await res.ToListAsync();
        }

        public async  Task<List<Order>> DispatchedOrder(long userid)
        {
            var res = from t in this.cntx.Orders
                      join t1 in this.cntx.OrderDispatches
                      on t.OrderId equals t1.OrderId
                      where t.UserId==userid
                      select t;
            return await res.ToListAsync();
        }

        public async Task<RepoResultDto> DispatchOrder(OrderDispatch rec)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
              await   this.cntx.AddAsync(rec);
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Order Dispatched Successfully";
            }
            catch(Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }

        public async Task<List<Order>> GetAll()
        {
            return await this.cntx.Orders.ToListAsync();
        }

        public async Task<Order> GetOrderById(long id)
        {
            return await this.cntx.Orders.FindAsync(id);
        }

        public async Task<List<Order>> NewOrders()
        {
            //   var res = from t in this.cntx.Orders where from t1 in this.cntx.OrderDispatches select t.OrderId;
            // var dispatched = from t in this.cntx.OrderDispatches select t.OrderId;
            //    var orders = from t in this.cntx.Orders where ! dispatched.ToList().Contains(t.OrderId) select t;
            var res = from t in this.cntx.Orders
                      where !(from t1 in this.cntx.OrderDispatches select t1.OrderId).Contains(t.OrderId)
                      select t;
            return await res.ToListAsync();
        }

        public  async Task<List<Order>> NewOrders(long userid)
        {
            var res = from t in this.cntx.Orders
                      where t.UserId==userid && !(from t1 in this.cntx.OrderDispatches select t1.OrderId).Contains(t.OrderId)
                      select t;
            return await res.ToListAsync();
        }

        public async Task<RepoResultDto> PlaceOrder(long userid, PaymentModeEnum paymentmode)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                Order orec = new Order();
                orec.OrderDate = DateTime.Now;
                if (paymentmode == PaymentModeEnum.CashOnDelivery)
                {
                    orec.IsPaid = false;
                }
                else
                {
                    orec.IsPaid = true;
                }
                orec.UserId = userid;
                var cart = await this.cartrepo.GetCart(userid);
                decimal amount = 0;
                foreach (var temp in cart)
                {
                    OrderDet ordet = new OrderDet();
                    ordet.BookId = temp.BookId;
                    ordet.Price = temp.Price;
                    ordet.Qty = temp.Qty;
                    orec.OrdersDets.Add(ordet);
                    amount += temp.Price * temp.Qty;
                }
                OrderPayment opayment = new OrderPayment();
                opayment.Remark = "";
                opayment.PaymentDate = DateTime.Now;
                opayment.PaymentMode = paymentmode;
                opayment.Amount = amount;
                orec.OrderPayments.Add(opayment);

                await this.cntx.Orders.AddAsync(orec);
                await this.cntx.SaveChangesAsync();
                var newcart = await this.cartrepo.GetCart(userid);
                foreach (var temp in newcart)
                {
                    this.cntx.Remove(temp);
                }
                await this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                string uname = this.cntx.Users.Find(userid).FullName;

                res.Message = $"Order for{uname} with amount{amount} Placed Successfully! ";

            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;
            }
            return res;
        }
    }
}
