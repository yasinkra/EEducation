using EEducation.Core.Service;
using EEducation.Model.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EEducation.WebUI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDbService<Category> _db;

        public HomeController(IDbService<Category> db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View(_db.GetAll());
        }
    }
}
