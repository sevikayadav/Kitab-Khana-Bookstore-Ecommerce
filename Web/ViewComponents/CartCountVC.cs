using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class CartCountVC:ViewComponent
    {
        ICartRepo cartrepo;
        public CartCountVC(ICartRepo CartRepo)
        {
            this.cartrepo = CartRepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
        Int64 userid=Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            int cnt = await this.cartrepo.GetCartCount(userid);
            return View(cnt);
        }
    }
}
