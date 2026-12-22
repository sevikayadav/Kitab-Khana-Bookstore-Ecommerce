using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class UserDispatchedOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public UserDispatchedOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));
            var res=await this.orepo.DispatchedOrder(userid);
            return View(res);
        }
    }
}
