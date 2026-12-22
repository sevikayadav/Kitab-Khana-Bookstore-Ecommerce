using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class NewOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public NewOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res=await this.orepo.NewOrders();
            return View(res);
        }
    }
}
