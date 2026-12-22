using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Runtime.InteropServices;
using Web.CustFilter;

namespace Web.Areas.BookStore.Controllers
{
    [Area("BookStore")]
    [StoreAuth]


    public class SubCategoriesController : Controller
    {
        IMainCategoryRepo mainCategoryRepo;
        ISubCategoryRepo subCategoryRepo;
        public SubCategoriesController(IMainCategoryRepo mainCategoryRepo,ISubCategoryRepo subCategoryRepo)
        {
            this.mainCategoryRepo = mainCategoryRepo;
            this.subCategoryRepo = subCategoryRepo;
        }

        public async Task<IActionResult>Index()
        {
            var res = await this.subCategoryRepo.GetAll();
          return  View(res);
         }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.MainCategories = new SelectList(await this.mainCategoryRepo.GetAll(), "MainCategoryId", "MainCategoryName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(SubCategory rec)
        {
            ViewBag.MainCategories = new SelectList(await this.mainCategoryRepo.GetAll(), "MainCategoryId", "MainCategoryName");
            if (ModelState.IsValid)
            {
             var res= await this.subCategoryRepo.Insert(rec);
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
          
            var rec = await this.subCategoryRepo.GetById(id);
            ViewBag.MainCategories = new SelectList(await this.mainCategoryRepo.GetAll(), "MainCategoryId", "MainCategoryName", rec.MainCategoryId);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(SubCategory rec)
        {
            ViewBag.MainCategories = new SelectList(await this.mainCategoryRepo.GetAll(), "MainCategoryId", "MainCategoryName",rec.MainCategoryId);
            if (ModelState.IsValid)
            {
                var res = await this.subCategoryRepo.Update(rec);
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
            var res = await this.subCategoryRepo.Delete(id);
            
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
        }
    }
}
