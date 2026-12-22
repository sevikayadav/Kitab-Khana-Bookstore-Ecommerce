using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;

namespace Web.ViewComponents
{
    public class SideBarVC:ViewComponent
    {
        IMainCategoryRepo repo;
        public SideBarVC(IMainCategoryRepo Repo)
        {
            this.repo = Repo;
        }
        //public async Task<IViewComponentResult> InvokeAsync()
        //{
        //    var res = await this.repo.GetAll();
        //    return view(res);
        //}
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res = await this.repo.GetAll();
            return View(res);
        }

    }
}
