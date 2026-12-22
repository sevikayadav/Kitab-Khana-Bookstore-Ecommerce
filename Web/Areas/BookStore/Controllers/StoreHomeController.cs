using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Web.CustFilter;

namespace Web.Areas.BookStore.Controllers
{
    [Area("BookStore")]
    [StoreAuth]

    public class StoreHomeController : Controller
    {
        IStoreRepo storeRepo;
        public StoreHomeController(IStoreRepo storerepo)
        {
            storeRepo = storerepo;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
            //return ("area index is found");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>ChangePassword(ChangePasswordDto rec)
        {
            if (ModelState.IsValid)
            {
                Int64 storeId = Convert.ToInt64(HttpContext.Session.GetString("BookStoreId"));
                var res = await this.storeRepo.ChangePassword(rec,storeId);
                //ModelState.AddModelError("", res.Message);
                TempData["Message"] = res.Message;
                return View();
              
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            Int64 storeId = Convert.ToInt64(HttpContext.Session.GetString("BookStoreId"));
            var rec = await this.storeRepo.GetById(storeId);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult>EditProfile(EditProfileDto rec)
        {
            if (ModelState.IsValid)
            {
                Int64 storeId = Convert.ToInt64(HttpContext.Session.GetString("BookStoreId"));
                var res = await this.storeRepo.EditProfile(rec, storeId);
                // ModelState.AddModelError("", res.Message);
                TempData["Message"] = res.Message;
            }
            return View(rec);
        }
    }
}
