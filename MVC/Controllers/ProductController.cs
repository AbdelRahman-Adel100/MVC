using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Controllers
{
   // [Route("test")]
    public class ProductController : Controller
    {
        [HttpGet("index")]
        public ContentResult Index()
        {
            return Content("<h5>Hello, World!</h5>", "text/html");
        }

        public IActionResult GetProducts()
        {
            var prod =new List<Product>()
            {
                new Product() { Id = 1, Name = "Product 1", Price = 10.99m },
                new Product() { Id = 2, Name = "Product 2", Price = 19.99m },
                new Product() { Id = 3, Name = "Product 3", Price = 5.99m }
            };
            return Json(prod);
        }

        [HttpGet("getProduct/{id:int}")]
        public IActionResult GetProductById(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }
            else if (id > 0)
            {
            var products = new List<Product>()
                {
                    new Product(){Id=1,Name="Product 1"},
                    new Product(){Id=2,Name="Product 2"},
                    new Product(){Id=3,Name="Product 3"},
                    new Product(){Id=4,Name="Product 4"},
                    new Product(){Id=5,Name="Product 5"},
                };
            return Json(products);
            }
            else
            {
                return NotFound();
            }
        }

        public IActionResult Search(Search search)
        {
            return Json(new {Code = search.Code, Name = search.Name, Price = search.Price });

        }

        public IActionResult Redirect()
        {
            return Redirect("https://www.linkedin.com/in/abdelrahman-adel88/");
        }

        public IActionResult DownloadingFile()
        {
            var filePath = System.IO.File.ReadAllBytes("wwwroot/Image/bg.png");
            return File(filePath, "application/image", "imageBg.png");
        }
    }
}
