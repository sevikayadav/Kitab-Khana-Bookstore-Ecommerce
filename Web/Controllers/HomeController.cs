using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Web.Controllers
{
    public class HomeController : Controller
    {
        IBookRepo repo;
        public HomeController(IBookRepo Repo)
        {
            repo = Repo;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> GetBooks(Int64 cid)
        {
            if (cid == 0)
            {
                var res = await this.repo.GetAll();
                return View(res);
            }
            else
            {
                   var res = await this.repo.GetByCategory(cid);
                return View(res);
            }
        }
    }
}
