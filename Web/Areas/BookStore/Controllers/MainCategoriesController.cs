using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using Web.CustFilter;

namespace Web.Areas.BookStore.Controllers
{
    [Area("BookStore")]
    [StoreAuth]

    public class MainCategoriesController : Controller
    {
        IMainCategoryRepo mainCategoryRepo;
        public MainCategoriesController(IMainCategoryRepo mainCategoryRepo)
        {
            this.mainCategoryRepo = mainCategoryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var res = await this.mainCategoryRepo.GetAll();
            return View(res);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(MainCategory rec)
        {
            if (ModelState.IsValid)
            {
             var res= await this.mainCategoryRepo.Insert(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Message"] = res.Message;
                    return View(rec);
                }
            }
            return View(rec);
        }

        [HttpGet]
        public async Task<IActionResult>Edit(Int64 id)
        {
            var rec = await this.mainCategoryRepo.GetById(id);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(MainCategory rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.mainCategoryRepo.Update(rec);
                if (res.IsSuccess)
                {
                    TempData["Message"] = res.Message;
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Message"] = res.Message;
                    return View(rec);
                }
            }
            return View(rec);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            var res = await this.mainCategoryRepo.Delete(id);
            
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
        }
    }
}
