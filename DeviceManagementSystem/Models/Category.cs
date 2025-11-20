using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeviceManagementSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Category Name")]
        public string CategoryName { get; set; }

        public virtual ICollection<CategoryProperty> CategoryProperties { get; set; }
        public virtual ICollection<Device> Devices { get; set; }

        public Category()
        {
            CategoryProperties = new HashSet<CategoryProperty>();
            Devices = new HashSet<Device>();
        }
    }
}