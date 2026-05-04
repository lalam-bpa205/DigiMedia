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

            //List<Project> projects = new List<Project>()
            //{
            //    new Project
            //    {
            //         Id = 1,
            //         Title = "E-commerce Platform for Fashion Brand",
            //         MajorName = "Web Development",
            //         ImageUrl = "/assets/images/blog-post-02.jpg",

            //    },
            //    new Project
            //    {
            //           Id = 2,
            //           Title = "Corporate Website for Tech Startup",
            //           MajorName = "UI/UX Design",
            //           ImageUrl = "/assets/images/blog-post-01.jpg",
            //    },
            //    new Project
            //    {
            //         Id = 3,
            //         Title = "Digital Marketing Campaign for Retail",
            //         MajorName = "Marketing",
            //         ImageUrl = "/assets/images/blog-post-03.jpg",
            //    },
            //    new Project
            //    {
            //        Id = 4,
            //        Title = "SEO Optimization for News Portal",
            //        MajorName = "SEO",
            //        ImageUrl = "/assets/images/blog-post-04.jpg",
            //    } ,
            //    new Project
            //    {
            //         Id = 5,
            //         Title = "Mobile App UI for Food Delivery",
            //         MajorName = "Mobile Design",
            //         ImageUrl = "/assets/images/blog-post-01.jpg",

            //Project projects1 = new Project
            //{

            //    Id = 1,
            //    Title = "E-commerce Platform for Fashion Brand",
            //    MajorName = "Web Development",
            //    ImageUrl = "/assets/images/blog-post-02.jpg",

            //};
            //Project projects2 = new Project
            //{
            //    Id = 2,
            //    Title = "Corporate Website for Tech Startup",
            //    MajorName = "UI/UX Design",
            //    ImageUrl = "/assets/images/blog-post-01.jpg",
            //};
            //Project projects3 = new Project
            //{
            //    Id = 3,
            //    Title = "Digital Marketing Campaign for Retail",
            //    MajorName = "Marketing",
            //    ImageUrl = "/assets/images/blog-post-03.jpg",
            //};
            //Project project4 = new Project
            //{
            //    Id = 4,
            //    Title = "SEO Optimization for News Portal",
            //    MajorName = "SEO",
            //    ImageUrl = "/assets/images/blog-post-04.jpg",
            //};
            //Project project5 = new Project
            //{
            //    Id = 5,
            //    Title = "Mobile App UI for Food Delivery",
            //    MajorName = "Mobile Design",
            //    ImageUrl = "/assets/images/blog-post-01.jpg"
            //};
            //_db.Projects.Add(projects1);
            //_db.Projects.Add(projects2);
            //_db.Projects.Add(projects3);
            //_db.Projects.Add(project4);
            //_db.Projects.Add(project5);
            //_db.SaveChanges();
            List<Project> project = _db.Projects
                .Where<Project>(p => !p.IsDeleted)
                .ToList();
            return View(project);
        }
    }
}
