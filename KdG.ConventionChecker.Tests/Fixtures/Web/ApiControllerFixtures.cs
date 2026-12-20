// ReSharper disable All
using Microsoft.AspNetCore.Mvc;

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ApiControllerRules.Bad
{
    [Route("api/products")]
    public class NoAttributeController : ControllerBase { }

    [ApiController]
    public class NoRouteController : ControllerBase { }

    [ApiController]
    [Route("products")]
    public class WrongPrefixController : ControllerBase { }

    [ApiController]
    [Route("api/product")]
    public class SingularController : ControllerBase { }
}

namespace KdG.ConventionChecker.Tests.Fixtures.Web.ApiControllerRules.Good
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase { }

    [ApiController]
    [Route("api/orders/{id}")]
    public class LiteralOrdersController : ControllerBase { }

    public class HomeController : Controller { }

    public abstract class BaseApiController : ControllerBase { }

    public class ProductService { }
}