using System.Diagnostics;
using Bilet_4.DAL;
using Bilet_4.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet_4.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var teamMembers = _context.TeamMembers.Take(3).ToList();
            return View(teamMembers);
        }
    }
}
