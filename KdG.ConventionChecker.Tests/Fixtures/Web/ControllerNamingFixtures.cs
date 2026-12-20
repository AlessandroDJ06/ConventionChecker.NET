// ReSharper disable All
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ControllerNaming.Bad
{
    public class Home : Controller { }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ControllerNaming.Good
{
    public class HomeController : Controller { }

    public class ProductsController : ControllerBase { }

    public abstract class BaseApi : ControllerBase { }

    public class ProductService { }
}