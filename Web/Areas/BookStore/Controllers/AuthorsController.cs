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
  

    public class AuthorsController : Controller
    {
     //   IBookRepo bookRepo;
        IAuthorRepo authorRepo;
       // ISubCategoryRepo subCategoryRepo;
        public AuthorsController(IBookRepo bookRepo,ISubCategoryRepo subCategoryRepo,IAuthorRepo authorRepo)
        {
          //  this.bookRepo = bookRepo;
            //this.subCategoryRepo = subCategoryRepo;
            this.authorRepo = authorRepo;
        }

        public async Task<IActionResult>Index()
        {
            var res = await this.authorRepo.GetAll();
          return  View(res);
         }
        [HttpGet]
        public async Task<IActionResult>Create()
        {
         //   ViewBag.SubCategories = new SelectList(await this.subCategoryRepo.GetAll(), "subCategoryId", "subCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(Author rec)
        {
          //  ViewBag.subCategories = new SelectList(await this.subCategoryRepo.GetAll(), "subCategoryId", "subCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName");

            if (ModelState.IsValid)
            {
             var res= await this.authorRepo.Insert(rec);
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
          
            var rec = await this.authorRepo.GetById(id);
         //   ViewBag.subCategories = new SelectList(await this.subCategoryRepo.GetAll(), "subCategoryId", "subCategoryName",rec.SubCategoryId);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Author rec)
        {
       //     ViewBag.subCategories = new SelectList(await this.subCategoryRepo.GetAll(), "subCategoryId", "subCategoryName", rec.SubCategoryId);
            if (ModelState.IsValid)
            {
                var res = await this.authorRepo.Update(rec);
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
            var res = await this.authorRepo.Delete(id);
            
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
        }
    }
}
