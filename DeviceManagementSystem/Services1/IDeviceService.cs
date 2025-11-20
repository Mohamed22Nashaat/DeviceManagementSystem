using System.Collections.Generic;
using DeviceManagementSystem.ViewModels;

namespace DeviceManagementSystem.Services1
{
    public interface IDeviceService
    {
        List<DeviceListViewModel> GetAllDevices();
        DeviceFormViewModel GetDeviceById(int id);
        DeviceFormViewModel CreateDeviceForm();
        void SaveDevice(DeviceFormViewModel viewModel);
        void UpdateDevice(DeviceFormViewModel viewModel);
        void DeleteDevice(int id);
        List<dynamic> GetCategoryProperties(int categoryId);
    }
}