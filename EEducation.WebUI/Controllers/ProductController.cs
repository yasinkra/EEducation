using EEducation.Core.Service;
using EEducation.Model.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EEducation.WebUI.Controllers
{
    public class ProductController : Controller
    {
        private readonly IDbService<Product> _db;

        public ProductController(IDbService<Product> db)
        {
            _db = db;
        }

        public IActionResult Detail(int id)
        {
            return View(_db.GetById(id));
        }
    }
}
