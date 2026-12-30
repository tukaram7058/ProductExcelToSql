using Microsoft.AspNetCore.Mvc;
using ProductExcelToSqlAPIusingAngular.Models;
using ProductExcelToSqlAPIusingAngular.Services;

namespace ProductExcelToSqlAPIusingAngular.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly ProductRepository _repository;

        public ProductController(ProductRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("import-excel")]

        public IActionResult ImportExcel(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                {
                    return BadRequest("Please select an Excel file.");
                }
                string extension =
                    Path.GetExtension(file.FileName).ToLower();

                if(extension != ".xlsx" && extension != ".xlsm")
                {
                    return BadRequest("Please upload an Excel .xlsx or .xlsm file.");
                }
                using var stream = file.OpenReadStream();

                List<Product> products = ExcelReader.ReadProducts(stream);

                if (products.Count == 0)
                {
                    return BadRequest("No product records found in Excel.");
                }
                int insertedCount = _repository.ImportProducts(products);

                List<Product> allProducts = _repository.GetAllProducts();

                List<Product> duplicateProducts = _repository.GetDuplicateProducts();

                return Ok(new
                {
                    Message = "Excel imported successfully",
                    ExcelRecords = products.Count,
                    InsertedRecords = insertedCount,
                    TotalRecords = allProducts.Count,
                    DuplicateRecords = duplicateProducts.Count
                });
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _repository.GetAllProducts();

            return Ok(new
            {
                TotalRecords = products.Count,
                Products = products
            });
        }

        [HttpGet("duplicates")]
        public IActionResult GetDuplicateProducts()
        {
            var products = _repository.GetDuplicateProducts();

            return Ok(new
            {
                DuplicateRecords = products.Count,
                Products = products
            });
        }

        [HttpDelete("remove-duplicates")]
        public IActionResult RemoveDuplicateProducts()
        {
            int deletedCount = _repository.RemoveDuplicateProducts();

            var allProducts = _repository.GetAllProducts();

            var duplicateProducts = _repository.GetDuplicateProducts();

            return Ok(new
            {
                Message = "Duplicate products removed successfully",
                DeletedRecords = deletedCount,
                TotalRecords = allProducts.Count,
                DuplicateRecords = duplicateProducts.Count
            });
        }
    }
}