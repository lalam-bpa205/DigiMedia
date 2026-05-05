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
        public IActionResult Create(Project projects)
        {
            if (!ModelState.IsValid) return View();
            _db.Projects.Add(projects);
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
            Project projects=_db.Projects.Find(id);
            projects.IsDeleted =true;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Restore(int? id)
        {
            Project projects = _db.Projects.Find(id);
            projects.IsDeleted = false;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Update(int? id)
        {
            Project projects=_db.Projects.Find(id);
            return View(projects);
        }

        [HttpPost]
        public IActionResult Update(Project projects)
        {
            if (!ModelState.IsValid) return View();
            Project oldProjects = _db.Projects.Find(projects.Id);
            oldProjects.ImageUrl = projects.ImageUrl;
            oldProjects.Title = projects.Title;
            oldProjects.MajorName = projects.MajorName;
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
