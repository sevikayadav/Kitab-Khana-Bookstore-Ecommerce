using Infra.Dtos;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class ManageUsersController : Controller
    {
        IUserRepo userrepo;
        public ManageUsersController(IUserRepo userrepo)
        {
            this.userrepo = userrepo;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Register(RegistrationDto rec) 
        {
            if (ModelState.IsValid)
            {
                var res = await  this.userrepo.Register(rec);
                if (res.IsSuccess)
                {
                    return RedirectToAction("SignIn","ManageUsers");
                }
                ModelState.AddModelError("", res.Message);    

            }
            return View(rec);
        
        
        }
        [HttpGet]
        public async Task<IActionResult> SignIn()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignIn(LoginDto rec)
        {
            LoginResultDto lres = new LoginResultDto();
            if (ModelState.IsValid)
            {
                var res = await this.userrepo.Login(rec);
                if (res.IsLoggedIn)
                {
                    HttpContext.Session.SetString("UserId", res.LoggedInId.ToString());
                    HttpContext.Session.SetString("UserName", res.LoggedInName.ToString());

                    return RedirectToAction("Index", "Home");

                }
                else
                {
                    ModelState.AddModelError("", res.Message);
                }

            }
            return View(rec);
        }
        public IActionResult SignOut()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("SignIn");

        }
    }
}
