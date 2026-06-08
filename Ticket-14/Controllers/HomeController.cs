using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ticket_14.DAL.Context;
using Ticket_14.Models;
using Ticket_14.ViewModels;

namespace Ticket_14.Controllers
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
            HomeVM vm = new HomeVM
            {
                Members = _context.Members.ToList()
            };
            
            return View(vm);
        }

    }
}
