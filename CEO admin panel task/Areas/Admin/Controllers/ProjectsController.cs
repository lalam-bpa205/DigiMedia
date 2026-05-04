using CEO_admin_panel_task.DAL.Context;
using CEO_admin_panel_task.Models;
using Microsoft.AspNetCore.Mvc;

namespace CEO_admin_panel_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectsController : Controller
    {
        private readonly AppDbContext _db;
        public ProjectsController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Project> projects = _db.Projects.ToList();
            return View(projects);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Project project)
        {
            _db.Projects.Add(project);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        //[HttpPost]
        //public IActionResult Delete(int? id)
        //{
        //    Project project = _db.Projects.Find(id);
        //    _db.Projects.Remove(project);
        //    _db.SaveChanges();
        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost]
        public IActionResult Delete(int? id)
        {
            Project project=_db.Projects.Find(id);
            project.IsDeleted =true;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Restore(int? id)
        {
            Project project = _db.Projects.Find(id);
            project.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
