using Microsoft.AspNetCore.Mvc;
using Route_MVC.Models;

namespace Route_MVC.Controllers
{
    //[Route("test")]  //conventional routing cant be used with thos controller
    public class ProductController : Controller
    {

        //public string Index()
        //{
        //    return "<h1>Hello from ProductController => Index Action</h1>";


        //}


        //public ContentResult Index()
        //{

        //    ContentResult result = new ContentResult()
        //    {
        //        Content = "<h1>Hello from ProductController => Index Action</h1>",
        //        ContentType = "text/html",
        //        StatusCode =200
        //    };
        //    return result;


        //}


        //public ContentResult Index()
        //{

        //    //ContentResult result = new ContentResult()
        //    //{
        //    //    Content = "<h1>Hello from ProductController => Index Action</h1>",
        //    //    ContentType = "text/html",
        //    //    StatusCode = 200
        //    //};
        //    return Content("<h1>Hello from ProductController => Index Action</h1>",
        //        "text/html");


        //}

        [HttpGet("index")]  //baseUrl/index

        //BaseUrl/Product
        //BaseUrl/Product/Index
        //BaseUrl/Product/Index/5
        //BaseUrl/Product/Index/ahmed


        public ViewResult Index()
        {

            return View();


        }

        //baseurl/product/getproducts

        [HttpGet("getproducts")]
        public IActionResult GetProducts()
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


        [HttpGet("getproductbyid/{id:int?}")]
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

        public IActionResult Redirect()
        {
            return Redirect("https://instructor.routeegypt.com/");
        }

        [HttpGet("downloadfile")]
        public IActionResult DownloadFile()
        {
            var file = System.IO.File.ReadAllBytes("wwwroot/PDF/pdf-sample_0.pdf");

            return File(file, "application/pdf", "pdf-sample_0_test.pdf");
        }


        //baseurl/product/getproductbycode/5
        //public IActionResult GetProductByCode(int code)
        //{
        //    return Json(new { Code = "P001", Name = "Product 1" });
        //}
        //[HttpGet("search/{code:int?}/{name?}")]
        //public IActionResult Search(SearchModel searchModel)
        //{
        //    return Json(new { Code = "P001", Name = "Product 1" });
        //}


        public IActionResult Search([FromQuery] int id, [FromForm] string name)
        {
            return Json(new { Code = "P001", Name = "Product 1" });
        }


    }
}
