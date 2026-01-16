using System.Diagnostics;
using Bilet_4.DAL;
using Bilet_4.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet_4.Areas.Admin.Controllers
{
    [Area("admin")]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
