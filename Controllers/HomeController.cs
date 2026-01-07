using Microsoft.AspNetCore.Mvc;
using MvcMovie.Data;
using MvcMovie.Models.ViewModels;

using System.Diagnostics;

namespace MvcMovie.Controllers
{
    public class HomeController(CMSDbContext context) : Controller
    {
        private readonly CMSDbContext _context = context;

        public IActionResult Index()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
