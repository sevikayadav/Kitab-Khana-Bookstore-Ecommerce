using Core;
using Infra.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Infra.Repositories
{
    public class CartRepo : ICartRepo
    {
        BookContext cntx;
        public CartRepo(BookContext bookcontext)
        {
            cntx = bookcontext;
        }
        public async  Task<RepoResultDto> AddtoCart(Int64 userid, Int64 bookid)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var rec = await this.cntx.Carts.SingleOrDefaultAsync(p => p.UserId == userid && p.BookId == bookid);
                if (rec != null)
                {
                    rec.Qty++;
                   await  this.cntx.SaveChangesAsync();
                }
                else
                {
                    var brec = await  this.cntx.Books.FindAsync(bookid);
                    Cart cartrec = new Cart();
                    cartrec.UserId = userid;
                    cartrec.BookId = bookid;
                    cartrec.Price = brec.Price;
                    cartrec.Qty = 1;
                    cartrec.AddedDate = DateTime.Now;
                 await this.cntx.Carts.AddAsync(cartrec);
                 await this.cntx.SaveChangesAsync();
                }
                res.IsSuccess = true;
                res.Message = "Book Added ToCart";
            }
            catch (Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;

            }
            return res;
        

        }
        public async Task<int> GetCartCount(Int64 userid)
        {
            int cnt =await this.cntx.Carts.Where(p => p.UserId == userid).CountAsync();
            return cnt;
        }
        public async Task<List<Cart>>GetCart(Int64 userid)
        {
            var res = await this.cntx.Carts.Where(p => p.UserId == userid).ToListAsync();
            return res;
        }
        public async Task<RepoResultDto>RemoveCart(Int64 cartid)
        {
            RepoResultDto res = new RepoResultDto();
            try
            {
                var cart =await  this.cntx.Carts.FindAsync(cartid);
               this.cntx.Carts.Remove(cart);
              await  this.cntx.SaveChangesAsync();
                res.IsSuccess = true;
                res.Message = "Cart Removed";
            }
            catch(Exception ex)
            {
                res.IsSuccess = false;
                res.Message = ex.Message;

            }
            return res;
        }

        //public async Task<RepoResultDto> PlaceOrder(long userid, PaymentModeEnum paymentmode)
        //{
        //    RepoResultDto res = new RepoResultDto();
        //    try
        //    {
        //        Order orec = new Order();
        //        orec.OrderDate = DateTime.Now;
        //        if (paymentmode == PaymentModeEnum.CashOnDelivery)
        //        {
        //            orec.IsPaid = false;
        //        }
        //        else
        //        {
        //            orec.IsPaid = true;
        //        }
        //        orec.UserId = userid;
        //        var cart =  await this.GetCart(userid);
        //        decimal amount = 0;
        //        foreach(var temp in cart)
        //        {
        //            OrderDet ordet = new OrderDet();
        //            ordet.BookId = temp.BookId;
        //            ordet.Price = temp.Price;
        //            ordet.Qty = temp.Qty;
        //            orec.OrdersDets.Add(ordet);
        //            amount += temp.Price * temp.Qty;
        //        }
        //        OrderPayment opayment = new OrderPayment();
        //        opayment.Remark = "";
        //        opayment.PaymentDate = DateTime.Now;
        //        opayment.PaymentMode = paymentmode;
        //        opayment.Amount = amount;
        //        orec.OrderPayments.Add(opayment);

        //      await  this.cntx.Orders.AddAsync(orec);
        //        await this.cntx.SaveChangesAsync();
        //        var newcart =await  GetCart(userid);
        //        foreach(var temp in newcart)
        //        {
        //            this.cntx.Remove(temp);
        //        }
        //        await this.cntx.SaveChangesAsync();
        //        res.IsSuccess = true;
        //        string uname =  this.cntx.Users.Find(userid).FullName;

        //        res.Message = $"Order for{uname} with amount{amount} Placed Successfully! ";

        //    }
        //    catch(Exception ex)
        //    {
        //        res.IsSuccess = false;
        //        res.Message = ex.Message;
        //    }
        //    return res;
        //}
    }
}
