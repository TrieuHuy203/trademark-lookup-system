// tests

using Microsoft.AspNetCore.Mvc;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;

namespace IPS.WebAdmin.Controllers
{
     [HasPermission(AppPermission.PriceConfig_View)]
     public class PriceConfigController : Controller
     {
          public IActionResult Index()
          {
               return View();
          }
     }
}