using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using DeviceManagementSystem.Data;
using DeviceManagementSystem.Models;
using DeviceManagementSystem.ViewModels;
using DeviceManagementSystem.Services1;

namespace DeviceManagementSystem.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly ApplicationDbContext _context;

        public DeviceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<DeviceListViewModel> GetAllDevices()
        {
            return _context.Devices
                .Include(d => d.DeviceCategory)
                .Select(d => new DeviceListViewModel
                {
                    Id = d.Id,
                    DeviceName = d.DeviceName,
                    CategoryName = d.DeviceCategory.CategoryName,
                    AcquisitionDate = d.AcquisitionDate,
                    Memo = d.Memo
                })
                .ToList();
        }

        public DeviceFormViewModel GetDeviceById(int id)
        {
            var device = _context.Devices
                .Include(d => d.PropertyValues)
                    .ThenInclude(pv => pv.PropertyItem)
                .Include(d => d.DeviceCategory)
                .FirstOrDefault(d => d.Id == id);

            if (device == null) return null;

            var viewModel = new DeviceFormViewModel
            {
                Id = device.Id,
                DeviceName = device.DeviceName,
                DeviceCategoryId = device.DeviceCategoryId,
                AcquisitionDate = device.AcquisitionDate,
                Memo = device.Memo
            };

            // Get properties for this device's category
            var categoryProperties = _context.CategoryProperties
                .Where(cp => cp.CategoryId == device.DeviceCategoryId)
                .Include(cp => cp.PropertyItem)
                .ToList();

            foreach (var cp in categoryProperties)
            {
                var existingValue = device.PropertyValues
                    .FirstOrDefault(pv => pv.PropertyItemId == cp.PropertyItemId);

                viewModel.Properties.Add(new PropertyValueViewModel
                {
                    PropertyItemId = cp.PropertyItemId,
                    PropertyDescription = cp.PropertyItem.PropertyDescription,
                    Value = existingValue?.PropertyValue
                });
            }

            return viewModel;
        }

        public DeviceFormViewModel CreateDeviceForm()
        {
            return new DeviceFormViewModel
            {
                AcquisitionDate = DateTime.Today
            };
        }

        public void SaveDevice(DeviceFormViewModel viewModel)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var device = new Device
                {
                    DeviceName = viewModel.DeviceName,
                    DeviceCategoryId = viewModel.DeviceCategoryId,
                    AcquisitionDate = viewModel.AcquisitionDate,
                    Memo = viewModel.Memo
                };

                _context.Devices.Add(device);
                _context.SaveChanges();

                // Save property values
                foreach (var property in viewModel.Properties)
                {
                    if (!string.IsNullOrWhiteSpace(property.Value))
                    {
                        var deviceProperty = new DevicePropertyValue
                        {
                            DeviceId = device.Id,
                            PropertyItemId = property.PropertyItemId,
                            PropertyValue = property.Value
                        };
                        _context.DevicePropertyValues.Add(deviceProperty);
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void UpdateDevice(DeviceFormViewModel viewModel)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var device = _context.Devices.Find(viewModel.Id);
                if (device == null) return;

                device.DeviceName = viewModel.DeviceName;
                device.DeviceCategoryId = viewModel.DeviceCategoryId;
                device.AcquisitionDate = viewModel.AcquisitionDate;
                device.Memo = viewModel.Memo;

                // Remove existing property values
                var existingProperties = _context.DevicePropertyValues
                    .Where(pv => pv.DeviceId == viewModel.Id)
                    .ToList();
                _context.DevicePropertyValues.RemoveRange(existingProperties);

                // Add new property values
                foreach (var property in viewModel.Properties)
                {
                    if (!string.IsNullOrWhiteSpace(property.Value))
                    {
                        var deviceProperty = new DevicePropertyValue
                        {
                            DeviceId = device.Id,
                            PropertyItemId = property.PropertyItemId,
                            PropertyValue = property.Value
                        };
                        _context.DevicePropertyValues.Add(deviceProperty);
                    }
                }

                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void DeleteDevice(int id)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var device = _context.Devices.Find(id);
                if (device != null)
                {
                    // Remove property values first
                    var properties = _context.DevicePropertyValues
                        .Where(pv => pv.DeviceId == id)
                        .ToList();
                    _context.DevicePropertyValues.RemoveRange(properties);

                    _context.Devices.Remove(device);
                    _context.SaveChanges();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public List<dynamic> GetCategoryProperties(int categoryId)
        {
            return _context.CategoryProperties
                .Where(cp => cp.CategoryId == categoryId)
                .Include(cp => cp.PropertyItem)
                .Select(cp => new
                {
                    Id = cp.PropertyItem.Id,
                    Description = cp.PropertyItem.PropertyDescription
                })
                .ToList<dynamic>();
        }
    }
}