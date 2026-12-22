using Core;
using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
using Web.CustFilter;

namespace Web.Areas.UserArea.Controllers
{

    [Area("UserArea")]
    [UserAuth]
    public class UserHomeController : Controller
    {
        IUserRepo UserRepo;
        public UserHomeController(IUserRepo userrepo)
        {
            UserRepo = userrepo;
        } 
        public IActionResult Index()
        {
            return View();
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
                Int64 userId = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
                var res = await this.UserRepo.ChangePassword(rec, userId);
                //  ModelState.AddModelError("", res.Message);
                TempData["Message"] = res.Message;
                return View(rec);

            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            var rec = await this.UserRepo.GetById(userid);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult>EditProfile(UserProfileDto rec)
        {
            if (ModelState.IsValid)
            {
                Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
                var res = await this.UserRepo.EditProfile(rec, userid);
                ModelState.AddModelError("", res.Message);
                TempData["Message"] = res.Message;
            }
            return View(rec);
        }


    }
}
