using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeviceManagementSystem.Models
{
    public class Device
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int DeviceCategoryId { get; set; }

        [Required]
        [Display(Name = "Acquisition Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime AcquisitionDate { get; set; }

        [StringLength(500)]
        public string Memo { get; set; }

        public virtual Category DeviceCategory { get; set; }
        public virtual ICollection<DevicePropertyValue> PropertyValues { get; set; }

        public Device()
        {
            PropertyValues = new HashSet<DevicePropertyValue>();
        }
    }
}