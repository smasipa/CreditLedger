using System.Diagnostics;
using CreditLedger.Web.Models;
using CreditLedger.Web.Routing;
using Microsoft.AspNetCore.Mvc;

namespace CreditLedger.Web.Controllers;

public sealed class ErrorController : Controller
{
    [Route(WebRoutes.Error)]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Index() =>
        View(new ErrorViewModel(Activity.Current?.Id ?? HttpContext.TraceIdentifier));
}
