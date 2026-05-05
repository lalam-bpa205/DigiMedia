using CEO_admin_panel_task.DAL.Context;
using CEO_admin_panel_task.Models;
using Microsoft.AspNetCore.Mvc;

namespace CEO_admin_panel_task.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext dbContext)
        {
            _db = dbContext;
        }
        public IActionResult Index()
        {
            List<Project> projects = _db.Projects
                .Where<Project>(p => !p.IsDeleted)
                .ToList();
            return View(projects);
        }
    }
}
