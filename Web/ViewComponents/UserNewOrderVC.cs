using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class UserNewOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public UserNewOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            Int64 userid = Convert.ToInt64(HttpContext.Session.GetString("UserId"));

            var res =await this.orepo.NewOrders(userid);
            return View(res);
        }
    }
}
