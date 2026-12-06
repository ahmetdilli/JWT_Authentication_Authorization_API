using JWT_Authentication_Authorization_API.ApiModels.Requests;
using JWT_Authentication_Authorization_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;

namespace JWT_Authentication_Authorization_API.Controllers
{
    /// <summary>
    /// Ürün Liste,Ekleme ve Id bazlı getirme işlemleri için kullanılan controller
    /// </summary>
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        /// <summary>
        /// Tüm ürünleri getirme
        /// </summary>
        /// <returns></returns>
        [HttpGet("all")]
        public IActionResult GetProductsAll()
        {
            var userName = User.FindFirstValue(ClaimTypes.Name);
            var userId = User.FindFirstValue("iss");
            var products = Product.Products;

            return Ok($"UserName: {userName}\nUserId: {userId}\n{JsonConvert.SerializeObject(products)}");
        }

        /// <summary>
        /// Id bazlı ürün getirme
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        [Authorize(Policy = "AdminPolicy")]
        [HttpGet("{productId}")]
        public IActionResult GetProductById(int productId)
        {
            if (Product.Products.Any(p => p.ProductId == productId))
            {
                var product = Product.Products.FirstOrDefault(p => p.ProductId == productId);

                return Ok(product);
            }
            else
            {
                return NotFound($"Product with id {productId} not found.");
            }
        }

        /// <summary>
        /// Urun Ekleme
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [Authorize(Roles ="Admin")] //Sadece Admin role sahip kullanıcılar bu endpointi kullanabilir.
        [HttpPost]
        public IActionResult ProductAdd([FromBody] ProductRequest request)
        {
            if (Product.Products.Any())
            {
                var addItemProduct = new Product { ProductId = request.ProductId, ProductName = request.ProductName };

                Product.Products.Add(addItemProduct);

                return Ok(addItemProduct);
            }

            return BadRequest("Product list is empty. Cannot add product.");
        }
    }
}
