using EEducation.Core.Service;
using EEducation.Model.Context;
using EEducation.Model.Entities;
using EEducation.Service.DbService;
using Microsoft.AspNetCore.Mvc;

namespace EEducation.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IDbService<Category> _db; // IDbService interface üzerinden Category model(tablo)'ni baz alacak bir nesne oluşturduk

        public CategoryController(IDbService<Category> db)
        {
            _db = db;
        }

        // Kategoriler Liste olarak gösterir
        public IActionResult Index()
        {
            return View(_db.GetAll());
        }

        // Kategori Ekleme Sayfasını gösterir
        public IActionResult Add()
        {
            return View();
        }

        // Yeni kategorinin dbye eklenmesini yapar
        [HttpPost]
        public IActionResult Add(Category c)
        {
            if (c.CategoryName != null && c.CategoryDescription != null)
            {
                return _db.Add(c) ? RedirectToAction("Index") : View();
            }

            ViewBag.CategoryAddError = "Yeni Kategori için Bütün Değerleri Giriniz";
            return View();
        }

        // Varolan kategori bilgisini bulur ve ekranda gösterir
        public IActionResult Update(int id)
        {
            return View(_db.GetById(id));
        }

        // Kategorinin değişen değerlerini güncelleyerek dbye yazacak
        [HttpPost]
        public IActionResult Update(Category c)
        {
            if (c.CategoryName != null && c.CategoryDescription != null)
            {
                return _db.Update(c) ? RedirectToAction("Index") : View();
            }

            ViewBag.CategoryUpdateError = "Kategori güncellemek için bütün değerleri giriniz";
            return View();
        }

        public IActionResult Delete(int id) 
        {
            if (id > 0)
            {
                // 1.yöntem
                //var record = _db.GetById(id);
                // return _db.Delete(record) ? RedirectToAction("Index") : View();
                //--------------------------------------------------------------------
                // 2.yöntem
                return _db.Delete(_db.GetById(id)) ? RedirectToAction("Index") : View();
            }

            return View();
        }
    }
}
