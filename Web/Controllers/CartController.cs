using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Shared;
using Web.CustFilter;

namespace Web.Controllers
{
    [UserAuth]
    public class CartController : Controller
    {
        ICartRepo cartrepo;
        IOrderRepo orderrepo;
        public CartController(ICartRepo CartRepo,IOrderRepo OrderRepo)
        {
            this.cartrepo = CartRepo;
            this.orderrepo = OrderRepo;

        }
        public async Task<IActionResult>AddtoCart(Int64 bookid)
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            var res = await this.cartrepo.AddtoCart(userid,bookid);
            TempData["Message"] = res.Message.ToString();
            return RedirectToAction("GetBooks","Home");
        }
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            var res = await this.cartrepo.GetCart(userid);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult>DeleteCart(Int64 cartid)
        {
            var res = await this.cartrepo.RemoveCart(cartid);
            TempData["Message"] = res.Message;
            return RedirectToAction("GetCart");
        }
        public IActionResult MakePayment(PaymentModeEnum PaymentMode)
        {
            if (PaymentMode == PaymentModeEnum.CashOnDelivery)
            {
                return RedirectToAction("PlaceOrder", new {paymentmode=PaymentMode});
            }
            else
            {
                return RedirectToAction("PaymentGateway", new {paymentmode=PaymentMode});
            }
        }
        public async Task<IActionResult> PlaceOrder(PaymentModeEnum paymentmode)
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            var res = await this.orderrepo.PlaceOrder(userid, paymentmode);
            if (res.IsSuccess)
            {
                ViewBag.Message = res.Message;
                return View();
            }
            else
            {
                TempData["Message"] = res.Message;
                return RedirectToAction("GetCart");
            }
            return View();
        }
        public IActionResult PaymentGateway(PaymentModeEnum paymentmode)
        {
            ViewBag.PaymentMode = paymentmode;
            return View();
        }
        public IActionResult AcceptPayemnt(PaymentGatewayDto rec,PaymentModeEnum PaymentMode)
        {
            return RedirectToAction("PlaceOrder", new { paymentmode = PaymentMode });

        }
    }
}
