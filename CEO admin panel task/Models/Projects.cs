using CEO_admin_panel_task.Models.Base;

namespace CEO_admin_panel_task.Models
{
    public class Project:BaseEntity
    {

        public string ImageUrl { get; set; }
        public string Title { get; set; }
        public string MajorName { get; set; }
    }
}
