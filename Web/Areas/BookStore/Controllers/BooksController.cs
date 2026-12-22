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
  

    public class BooksController : Controller
    {
        IBookRepo bookRepo;
        IAuthorRepo authorRepo;
        ISubCategoryRepo subCategoryRepo;
        IMainCategoryRepo maincategoryrepo; 
        IWebHostEnvironment env;
        public BooksController(IBookRepo bookRepo,ISubCategoryRepo subCategoryRepo,IAuthorRepo authorRepo,IWebHostEnvironment env,IMainCategoryRepo MainCategoryRepo)
        {
            this.bookRepo = bookRepo;
            this.subCategoryRepo = subCategoryRepo;
            this.maincategoryrepo = MainCategoryRepo;
            this.authorRepo = authorRepo;
            this.env = env;
        }

        public async Task<IActionResult>Index()
        {
            var res = await this.bookRepo.GetAll();
          return  View(res);
         }
        [HttpGet]
        public async Task<IActionResult>Create()
        {
            //ViewBag.SubCategories = new SelectList(await this.subCategoryRepo.GetAll(), "SubCategoryId", "SubCategoryName");
            ViewBag.MainCategories = new SelectList(await this.maincategoryrepo.GetAll(), "MainCategoryId", "MainCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName");
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(Book rec)
        {
            //ViewBag.SubCategories = new SelectList(await this.subCategoryRepo.GetAll(), "SubCategoryId", "SubCategoryName");
            ViewBag.MainCategories = new SelectList(await this.maincategoryrepo.GetAll(), "MainCategoryId", "MainCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName");

            if (ModelState.IsValid)
            {
                if (rec.File == null || rec.File.Length == 0)
                {
                    ModelState.AddModelError("File", "Please Upload File");
                    return View(rec);
                }
                else
                {
                    string folderpath = Path.Combine(this.env.WebRootPath, "BookPhotos");
                    string filepath = Path.Combine(folderpath, rec.File.FileName);
                    FileStream fs = new FileStream(filepath, FileMode.Create);
                    rec.File.CopyTo(fs);
                    fs.Close();
                    rec.FilePath = "/BookPhotos/" + rec.File.FileName;
                }
             var res= await this.bookRepo.Insert(rec);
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
        public async Task<IActionResult> Edit(Int64 id)
        {
            var rec = await this.bookRepo.GetById(id);
            ViewBag.SubCategories = new SelectList(await this.subCategoryRepo.GetAll(), "SubCategoryId", "SubCategoryName", rec.SubCategoryId);
            ViewBag.MainCategories = new SelectList(await this.maincategoryrepo.GetAll(), "MainCategoryId", "MainCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName", rec.AuthorId);

            return View(rec);
        }
         
        [HttpPost]
        public async Task<IActionResult> Edit(Book rec)
        {
            ViewBag.SubCategories = new SelectList(await this.subCategoryRepo.GetAll(), "SubCategoryId", "SubCategoryName", rec.SubCategoryId);
            ViewBag.MainCategories = new SelectList(await this.maincategoryrepo.GetAll(), "MainCategoryId", "MainCategoryName");
            ViewBag.Authors = new SelectList(await this.authorRepo.GetAll(), "AuthorId", "AuthorName",rec.AuthorId);

            if (ModelState.IsValid)
            {
                if (rec.File != null) 
                {

                  if(rec.File.Length > 0)
                {
                        string folderpath = Path.Combine(this.env.WebRootPath, "BookPhotos");
                        string filepath = Path.Combine(folderpath, rec.File.FileName);
                        FileStream fs = new FileStream(filepath, FileMode.Create);
                        rec.File.CopyTo(fs);
                        fs.Close();
                        rec.FilePath = "/BookPhotos/" + rec.File.FileName;
                    }
                }
                var res = await this.bookRepo.Update(rec);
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
            var res = await this.bookRepo.Delete(id);
            
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
        }
    }
}
