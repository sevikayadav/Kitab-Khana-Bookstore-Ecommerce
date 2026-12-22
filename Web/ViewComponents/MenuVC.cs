using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.ViewComponents
{
    public class MenuVC:ViewComponent
    {
        IMainCategoryRepo mainCategory;
        public MenuVC(IMainCategoryRepo category)
        {
            mainCategory = category;
        }

        //public async Task<IViewComponentResult> InvokeAsync()
        //{
        //    return View();
        //}
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var res = await this.mainCategory.GetAll();
            return View(res);
        }
    }
}
