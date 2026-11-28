using Microsoft.AspNetCore.Mvc;
using MVCAssignment01.Models;


namespace MVCAssignment01.Controllers
{
    public class ProductController : Controller
    {
        // CLR
        // attribute routing
        //[Route("[controller]/ahmed/[action]")]
        [HttpPost]
        public Product GetProductByID(int id)
        {
            return new Product { Id = id, Name = "Iphone", Price = 20 };
        }

        // Action : public Non-Static (Object Member Function)
        // Action Result : Built-In Datatype used as return type for Action 

        //[HttpGet]
        //public List<Product> GetProduct()
        //{
        //    return new List<Product>
        //    {
        //        new Product() { Id = 1 , Name = "P1" , Price = 20 },
        //        new Product() { Id = 2 , Name = "P2" , Price = 14 },
        //        new Product() { Id = 3 , Name = "P3" , Price = 25 }
        //    };
        //}

        public JsonResult GetProduct()
        {
            return new JsonResult(new List<Product>()
            {
                new Product() { Id = 1 , Name = "P1" , Price = 20 },
                new Product() { Id = 2 , Name = "p2" , Price = 14 },
                new Product() { Id = 3 , Name = "p3" , Price = 25 }
            });
        }

        [HttpGet]

        public ViewResult Index()
        {
            return new ViewResult();
        }
        //[HttpPost("fun01")]
        [HttpGet]
        public FileContentResult Download()
        {
            var Baytes = System.IO.File.ReadAllBytes("wwwroot/files/Notes.txt");
            return new FileContentResult(Baytes, "application/txt");
        }
        public RedirectResult Redirect()
        {
            return new RedirectResult("https://www.google.com");
        }

        [HttpGet]
        public RedirectToActionResult RedirectAction()
        {
            return RedirectToAction("Index", "ProductController", null);
        }

        public IActionResult Test(int id)
        {
            if (id == 1)
                return View();
            else if (id == 2)
                return Json(new Product { Id = id, Name = "Iphone", Price = 20 });
            else if (id == 3)
                return Redirect("https://www.google.com");
            else
                return View();
        }

        // Verb : Get Or Post Or Put , Patch , Delete
    }

}
