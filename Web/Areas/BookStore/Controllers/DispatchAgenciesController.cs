using Core;
using Infra.Repositories;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;
using Web.CustFilter;

namespace Web.Areas.BookStore.Controllers
{
    [Area("BookStore")]
    [StoreAuth]

    public class DispatchAgenciesController : Controller
    {
        IDispatchAgencyRepo dispatchAgencyRepo;
        public DispatchAgenciesController(IDispatchAgencyRepo dispatchAgencyRepo)
        {
            this.dispatchAgencyRepo = dispatchAgencyRepo;
        }

        public async Task<IActionResult> Index()
        {
            var res = await this.dispatchAgencyRepo.GetAll();
            return View(res);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult>Create(DispatchAgency rec)
        {
            if (ModelState.IsValid)
            {
                // var res = await this.dispatchAgencyRepo.Insert(rec) ;
                var res = await this.dispatchAgencyRepo.Insert(rec);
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
            var rec = await this.dispatchAgencyRepo.GetById(id);
            return View(rec);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(DispatchAgency rec)
        {
            if (ModelState.IsValid)
            {
                var res = await this.dispatchAgencyRepo.Update(rec);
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
            var res = await this.dispatchAgencyRepo.Delete(id);
            
                TempData["Message"] = res.Message;
                return RedirectToAction("Index");
        }
    }
}
