using Microsoft.AspNetCore.Mvc;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class ProductController : Controller
    {
        private static List<Product> _products = new List<Product>
        {
        new Product { Id = 1, Name = "Product 1", Price = 10.0f },
        new Product { Id = 2, Name = "Product 2", Price = 20.0f },
        new Product { Id = 3, Name = "Product 3", Price = 30.0f },
        new Product { Id = 4, Name = "Product 4", Price = 40.0f }
        };
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _products.ToList();
            return View(products);
        }
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            _products.Add(product);
            return RedirectToAction("GetAllProducts");

        }

    }
}
