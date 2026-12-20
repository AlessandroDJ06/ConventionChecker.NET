// ReSharper disable All
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ControllerBaseInheritance.Bad
{
    [ApiController]
    public class ProductsController : Controller { }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ControllerBaseInheritance.Good
{
    [ApiController]
    public class ProductsController : ControllerBase { }

    public class HomeController : Controller { }

    [ApiController]
    public abstract class BaseApiController : Controller { }

    public class ProductService { }
}