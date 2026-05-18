using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Utilities.Extensions;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class MeterReadingsController : Controller
{
    private readonly IMeterReadingService _meterReadingService;
    private readonly IRoomService _roomService;

    public MeterReadingsController(IMeterReadingService meterReadingService, IRoomService roomService)
    {
        _meterReadingService = meterReadingService;
        _roomService = roomService;
    }

    public async Task<IActionResult> Index()
    {
        var items = await _meterReadingService.GetAllAsync();
        return View(items);
    }

    public async Task<IActionResult> Create()
    {
        var model = new MeterReadingDto
        {
            ReadingMonth = DateTime.Today.Month,
            ReadingYear = DateTime.Today.Year
        };

        await PrepareCreateViewAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MeterReadingDto model)
    {
        if (!ModelState.IsValid)
        {
            await PrepareCreateViewAsync(model);
            return View(model);
        }

        var result = await _meterReadingService.CreateAsync(model, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!result.Success)
        {
            await PrepareCreateViewAsync(model);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetDefaults(int roomId, int readingMonth, int readingYear)
    {
        if (roomId <= 0 || readingMonth is < 1 or > 12 || readingYear < 2020)
        {
            return BadRequest();
        }

        var defaults = await _meterReadingService.GetDefaultsAsync(roomId, readingMonth, readingYear);
        return Json(defaults);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _meterReadingService.DeleteAsync(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    private async Task PrepareCreateViewAsync(MeterReadingDto model)
    {
        var rooms = await _roomService.GetAllRoomsAsync();

        if (model.RoomId <= 0)
        {
            model.RoomId = rooms.FirstOrDefault()?.Id ?? 0;
        }

        ViewBag.Rooms = new SelectList(rooms, "Id", "RoomCode", model.RoomId);

        if (model.RoomId <= 0 || model.ReadingMonth is < 1 or > 12 || model.ReadingYear < 2020)
        {
            model.PreviousElectricNumber = 0;
            model.PreviousWaterNumber = 0;
            ViewBag.PreviousReadingLabel = "Chọn phòng để hệ thống tự lấy chỉ số cũ.";
            return;
        }

        var defaults = await _meterReadingService.GetDefaultsAsync(model.RoomId, model.ReadingMonth, model.ReadingYear);
        model.PreviousElectricNumber = defaults.PreviousElectricNumber;
        model.PreviousWaterNumber = defaults.PreviousWaterNumber;
        ViewBag.PreviousReadingLabel = defaults.PreviousReadingLabel;
    }
}

