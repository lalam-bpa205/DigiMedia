using CEO_admin_panel_task.Models;
using Microsoft.EntityFrameworkCore;

namespace CEO_admin_panel_task.DAL.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Project> Projects { get; set; }
    }
}
