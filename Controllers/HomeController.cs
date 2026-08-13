using CURDUSingAsyncAwaitEx.Models;
using CURDUSingAsyncAwaitEx.Respositories;
using Microsoft.AspNetCore.Mvc;

namespace CURDUSingAsyncAwaitEx.Controllers
{
    public class HomeController : Controller
    {
        IProduct repo;
        public HomeController(IProduct repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            var res = await this.repo.GetAll();
            return View(res);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product rec)
        {
            if (ModelState.IsValid)
            {
                await this.repo.Insert(rec);
                return RedirectToAction("Index");
            }
            return View(rec);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Int64 id)
        {
            var rec = await this.repo.GetById(id);
            return View(rec);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Product rec)
        {
            if (ModelState.IsValid)
            {
                await this.repo.Update(rec);
                return RedirectToAction("Index");
            }
            return View(rec);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Int64 id)
        {
            await this.repo.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
