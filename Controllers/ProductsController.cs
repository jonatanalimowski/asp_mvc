using ASPMVC.Models;
using ASPMVC.Service;
using Microsoft.AspNetCore.Mvc;

namespace ASPMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductRepository _repo;
        public ProductsController(ProductRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var products = _repo.GetAll();
            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _repo.GetById(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Product product)
        {
            if (!ModelState.IsValid)
            {
                return View(product);
            }

            _repo.Add(product);
            TempData["Success"] = $"Dodano produkt „{product.Name}”.";
            return RedirectToAction(nameof(Index));
        }
    }
}
