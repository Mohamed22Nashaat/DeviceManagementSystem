using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DeviceManagementSystem.Models
{
    public class DevicePropertyValue
    {
        [Key, Column(Order = 0)]
        public int DeviceId { get; set; }

        [Key, Column(Order = 1)]
        public int PropertyItemId { get; set; }

        [Required]
        [StringLength(500)]
        [Display(Name = "Value")]
        public string PropertyValue { get; set; }

        public virtual Device Device { get; set; }
        public virtual PropertyItem PropertyItem { get; set; }
    }
}