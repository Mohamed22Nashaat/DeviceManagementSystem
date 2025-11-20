using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DeviceManagementSystem.ViewModels;
using DeviceManagementSystem.Data;
using DeviceManagementSystem.Services1;

namespace DeviceManagementSystem.Controllers
{
    public class DevicesController : Controller
    {
        private readonly IDeviceService _deviceService;
        private readonly ApplicationDbContext _context;

        public DevicesController(IDeviceService deviceService, ApplicationDbContext context)
        {
            _deviceService = deviceService;
            _context = context;
        }

        // GET: Devices
        public IActionResult Index()
        {
            var devices = _deviceService.GetAllDevices();
            return View(devices);
        }

        // GET: Devices/Create
        public IActionResult Create()
        {
            var viewModel = _deviceService.CreateDeviceForm();
            ViewBag.Categories = _context.Categories.ToList();
            return View(viewModel);
        }

        // POST: Devices/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DeviceFormViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _deviceService.SaveDevice(viewModel);
                    TempData["SuccessMessage"] = "Device created successfully!";
                    return RedirectToAction("Index");
                }

                ViewBag.Categories = _context.Categories.ToList();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the device: " + ex.Message);
                ViewBag.Categories = _context.Categories.ToList();
                return View(viewModel);
            }
        }

        // GET: Devices/Edit/5
        public IActionResult Edit(int id)
        {
            var viewModel = _deviceService.GetDeviceById(id);
            if (viewModel == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(viewModel);
        }

        // POST: Devices/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(DeviceFormViewModel viewModel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _deviceService.UpdateDevice(viewModel);
                    TempData["SuccessMessage"] = "Device updated successfully!";
                    return RedirectToAction("Index");
                }

                ViewBag.Categories = _context.Categories.ToList();
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the device: " + ex.Message);
                ViewBag.Categories = _context.Categories.ToList();
                return View(viewModel);
            }
        }

        // GET: Devices/Delete/5
        public IActionResult Delete(int id)
        {
            var viewModel = _deviceService.GetDeviceById(id);
            if (viewModel == null)
            {
                return NotFound();
            }
            return View(viewModel);
        }

        // POST: Devices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _deviceService.DeleteDevice(id);
                TempData["SuccessMessage"] = "Device deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while deleting the device: " + ex.Message;
                return RedirectToAction("Delete", new { id });
            }
        }

        // AJAX: Get properties for category
        public JsonResult GetPropertiesByCategory(int categoryId)
        {
            var properties = _deviceService.GetCategoryProperties(categoryId);
            return Json(properties);
        }
    }
}