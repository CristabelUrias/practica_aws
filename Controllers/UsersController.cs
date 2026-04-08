using Microsoft.AspNetCore.Mvc;
using AwsAspNetApp.Data;
using AwsAspNetApp.Models;
using System.Linq;

namespace AwsAspNetApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;   // ✅ DECLARACIÓN

        public UsersController(AppDbContext context)  // ✅ CONSTRUCTOR
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}