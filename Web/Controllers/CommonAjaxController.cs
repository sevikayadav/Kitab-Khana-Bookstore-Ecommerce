using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class CommonAjaxController : Controller
    {
        ISubCategoryRepo subcategory;
        public CommonAjaxController(ISubCategoryRepo subcategory)
        {
            this.subcategory = subcategory;
        }

        public async Task<JsonResult> GetSubCategories(Int64 id)
        {
            var res=await this.subcategory.GetByMainCategory(id);
            return Json(res);
        }
    }
}
