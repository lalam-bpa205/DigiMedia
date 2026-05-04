namespace CEO_admin_panel_task.Models.Base
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public bool IsDeleted { get; set; }=false;
    }
}
