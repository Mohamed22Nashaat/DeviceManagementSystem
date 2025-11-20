using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeviceManagementSystem.Models
{
    public class PropertyItem
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Property Description")]
        public string PropertyDescription { get; set; }

        public virtual ICollection<CategoryProperty> CategoryProperties { get; set; }
        public virtual ICollection<DevicePropertyValue> DevicePropertyValues { get; set; }

        public PropertyItem()
        {
            CategoryProperties = new HashSet<CategoryProperty>();
            DevicePropertyValues = new HashSet<DevicePropertyValue>();
        }
    }
}