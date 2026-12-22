using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class DispatchedOrderVC:ViewComponent
    {
        IOrderRepo orepo;
        public DispatchedOrderVC(IOrderRepo orepo)
        {
            this.orepo = orepo;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res=await this.orepo.DispatchedOrder();
            return View(res);
        }
    }
}
