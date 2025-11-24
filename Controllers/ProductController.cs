using CRUDwithWebAPI.DAL;
using CRUDwithWebAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CRUDwithWebAPI.Controllers
{
    [ApiController]                     // 👈 Add this
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly MyAppDbContext _context;

        public ProductController(MyAppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetProducts()
        //public IActionResult GetAllProducts()
        {
            try {
                var products = _context.Products.ToList();
                if (products.Count == 0)
                {
                    return NotFound("No Products Found");
                }
                return Ok(products);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }

        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        //public IActionResult GetProductById(int id)
        {
            try {
                var product = _context.Products.Find(id);
                if (product == null)
                {
                    return NotFound("Product Not Found");
                }
                return Ok(product);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Post(Product model)
        //public IActionResult CreateProduct(Product model)
        {
            try
            {
                _context.Products.Add(model);
                _context.SaveChanges();
                return Ok("Product Created Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPut]
        public IActionResult Put(Product model)
        //public IActionResult UpdateProduct(Product model)
        {
            try
            {
                if (model == null || model.Id == 0)
                {
                    if (model == null)
                    {
                        return BadRequest("Invalid Product Data");
                    }
                    else if (model.Id == 0)
                    { 
                        return BadRequest("Product Id is required");
                    }
                }
                var product = _context.Products.Find(model.Id);
                if(product == null)
                {
                    return NotFound("Product Not Found");
                }
                product.ProductName = model.ProductName;
                product.Price = model.Price;
                product.Quantity = model.Quantity;
                _context.SaveChanges();
                return Ok("Product Updated Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var product = _context.Products.Find(id);
                if (product == null)
                {
                    return NotFound("Product is not available");
                }
                _context.Products.Remove(product);
                _context.SaveChanges();
                return Ok("Product DeletedSuccessfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
