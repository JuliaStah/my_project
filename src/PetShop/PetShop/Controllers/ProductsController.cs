using Microsoft.AspNetCore.Mvc;
using PetShop.Models;

namespace PetShop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class ProductsController : ControllerBase
    {
        private static List<Product> _products = new List<Product>
        {
            new Product { Id = 1, Name = "Корм для собак", Category = "Корма", Price = 5000, Stock = 12, Description = "Вкусный и качественный корм для вашего питомца!" },
            new Product { Id = 2, Name = "Игрушка-пищалка", Category = "Игрушки", Price = 2000, Stock = 20, Description = "Игрушка для вашего питомца!" }
        };


        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_products);
        }


        [HttpGet("{id}")]
        public IActionResult GetProduct(int id)
        {
            var product = _products.FirstOrDefault(a => a.Id == id);
            if (product == null)
            {
                return BadRequest("Товар с таким ID не найден!");
            }

            return Ok(product);
        }


        [HttpPost]
        public IActionResult CreateProduct(string name, string category, decimal price, int stock, string description)
        {
            var product = new Product
            {
                Id = _products.Max(a => a.Id) + 1,
                Name = name,
                Category = category,
                Price = price,
                Stock = stock,
                Description = description
            };

            _products.Add(product);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        [HttpPut]
        public IActionResult UpdateProduct(int id, string name, string category, decimal price, int stock, string description)
        {
            var product = _products.FirstOrDefault(a => a.Id == id);
            if (product == null)
            {
                return BadRequest("Товар с таким ID не найден!");
            }

            product.Name = name;
            product.Category = category;
            product.Price = price;
            product.Stock = stock;
            product.Description = description;

            return Ok();
        }

        [HttpDelete]
        public IActionResult DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(a => a.Id == id);
            if (product == null)
            {
                return BadRequest("Товар с таким ID не найден!");
            }

            _products.Remove(product);
            return Ok();
        }
    }
