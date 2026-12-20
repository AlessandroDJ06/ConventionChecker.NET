// ReSharper disable All
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Tests.Fixtures.Web.HttpAttributeRules.Bad
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        public IActionResult GetAll() => Ok();
    }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Web.HttpAttributeRules.Good
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        public string Title { get; set; } = "";

        [HttpGet] public IActionResult GetAll() => Ok();
        [HttpPost] public IActionResult Create() => Ok();
        [HttpPut] public IActionResult Update() => Ok();
        [HttpDelete] public IActionResult Delete() => Ok();

        [NonAction] public bool IsValid() => true;

        private bool IsAllowed() => true;
    }

    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }

    public abstract class BaseApiController : ControllerBase
    {
        public IActionResult Ping() => Ok();
    }

    public class ProductService
    {
        public void Save() { }
    }
}