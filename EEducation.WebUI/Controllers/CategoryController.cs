using EEducation.Core.Service;
using EEducation.Model.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EEducation.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IDbService<Product> _db;

        public CategoryController(IDbService<Product> db)
        {
            _db = db;
        }

        public IActionResult Products(int id)
        {
            return View(_db.GetAll().Where(x => x.CategoryId == id).ToList());
        }
    }
}
