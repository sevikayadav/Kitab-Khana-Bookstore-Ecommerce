using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Areas.BookStore.Controllers
{
    
    public class ManageStoreController : Controller
    {
        IStoreRepo _storerepo;
        public ManageStoreController(IStoreRepo storerepo)
        {
           this. _storerepo = storerepo;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto rec)
        {
            if (ModelState.IsValid)
            {
             var res= await this._storerepo.Login(rec);
                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("BookStoreId", res.LoggedInId.ToString());
                    HttpContext.Session.SetString("StoreName", res.LoggedInName);
                    return RedirectToAction("Index","StoreHome", new {area = "BookStore" });
                }
                ModelState.AddModelError("", res.Message);
                return View(rec);
            }
            return View(rec);
        }
    }
}
