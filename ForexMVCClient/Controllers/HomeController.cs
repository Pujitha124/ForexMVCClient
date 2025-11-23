using System.Diagnostics;
using ForexMVCClient.Models;
using Microsoft.AspNetCore.Mvc;

namespace ForexMVCClient.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var token = HttpContext.Session.GetString("JWT");
            ViewBag.JWT = token;
            return View();
        }
    }
}