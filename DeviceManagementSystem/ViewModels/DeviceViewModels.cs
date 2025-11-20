using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DeviceManagementSystem.ViewModels
{
    public class DeviceFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Device Name")]
        public string DeviceName { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int DeviceCategoryId { get; set; }

        [Required]
        [Display(Name = "Acquisition Date")]
        [DataType(DataType.Date)]
        public DateTime AcquisitionDate { get; set; }

        [Display(Name = "Memo")]
        public string Memo { get; set; }

        public List<PropertyValueViewModel> Properties { get; set; }

        public DeviceFormViewModel()
        {
            Properties = new List<PropertyValueViewModel>();
        }
    }

    public class PropertyValueViewModel
    {
        public int PropertyItemId { get; set; }
        public string PropertyDescription { get; set; }
        public string Value { get; set; }
    }

    public class DeviceListViewModel
    {
        public int Id { get; set; }
        public string DeviceName { get; set; }
        public string CategoryName { get; set; }
        public DateTime AcquisitionDate { get; set; }
        public string Memo { get; set; }
    }
}