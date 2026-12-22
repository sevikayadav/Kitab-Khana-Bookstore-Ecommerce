using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class OrderVC:ViewComponent
    {
        IOrderRepo repo;
        public OrderVC(IOrderRepo Repo)
        {
            this.repo = Repo;
        }
        public async Task<IViewComponentResult> InvokeAsync(Int64 orderid)
        {
            var orec =  await this.repo.GetOrderById(orderid);
            return View(orec);
        }
    }
}
