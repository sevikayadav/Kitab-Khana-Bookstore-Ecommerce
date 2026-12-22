using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.WebSockets;
using Web.CustFilter;

namespace Web.Areas.BookStore.Controllers
{

    [Area("BookStore")]
    [StoreAuth]
    public class OrdersController : Controller
    {
        IOrderRepo repo;
        IDispatchAgencyRepo drepo;
        public OrdersController(IOrderRepo orderrepo,IDispatchAgencyRepo Drepo)
        {
            repo = orderrepo;
            drepo = Drepo;
        }
        public async Task<IActionResult> GetOrders()
        {
            var res =  await this.repo.GetAll();
            return View(res);
        }
        public async Task<IActionResult>Details(Int64 orderid)
        {
            var rec = await  this.repo.GetOrderById(orderid);
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> DispatchOrder(Int64 orderid)
        {
            ViewBag.OrderId = orderid;
            ViewBag.DispatchAgencies = new SelectList(await this.drepo.GetAll(), "DispatchAgencyId", "DispatchAgencyName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> DispatchOrder(OrderDispatch rec) 
        {

            ViewBag.DispatchAgencies = new SelectList(await this.drepo.GetAll(), "DispatchAgencyId", "DispatchAgencyName");
            if (ModelState.IsValid)
            {
                var res = await this.repo.DispatchOrder(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                   return  RedirectToAction("GetOrders");
                }
                else
                {
                    TempData["Message"] = res.Message;
                    return View(rec);
                }
            }
            return View(rec);



        }
        public async Task<IActionResult> DispatchDetails(Int64 orderid)
        {
            var rec = await this.repo.GetOrderById(orderid);
            return View(rec);
        }
    }
}
