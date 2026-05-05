using CEO_admin_panel_task.Models.Base;
using System.ComponentModel.DataAnnotations;

namespace CEO_admin_panel_task.Models
{
    public class Project:BaseEntity
    {
        //ImageUrl Validations
        [Required(ErrorMessage="ImgeUrl is required...")]
        [StringLength(255, ErrorMessage = "ImageUrl must be less than 255 characters...")]
        public string ImageUrl { get; set; }


        //Title Validations
        [Required(ErrorMessage = "Title is required...")]
        [StringLength(100, ErrorMessage = "Title must be less than 100 characters...")]
        public string Title { get; set; }


        //MajorName Validations
        [Required(ErrorMessage = "MajorName is required...")]
        [StringLength(100, ErrorMessage = "MajorName must be less than 100 characters...")]
        public string MajorName { get; set; }
    }
}
