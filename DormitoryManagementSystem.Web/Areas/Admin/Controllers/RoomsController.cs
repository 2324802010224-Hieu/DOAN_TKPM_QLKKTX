using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class RoomsController : Controller
{
    private readonly IRoomService _roomService;

    public RoomsController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    public async Task<IActionResult> Index()
    {
        var rooms = await _roomService.GetAllRoomsAsync();
        return View(rooms);
    }

    public async Task<IActionResult> Details(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        return room is null ? NotFound() : View(room);
    }

    public IActionResult Create()
    {
        return View(new RoomFormDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoomFormDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _roomService.CreateAsync(model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        if (!result.Success)
        {
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        if (room is null)
        {
            return NotFound();
        }

        var dto = new RoomFormDto
        {
            Id = room.Id,
            RoomCode = room.RoomCode,
            Building = room.Building,
            Floor = room.Floor,
            Capacity = room.Capacity,
            CurrentOccupancy = room.CurrentOccupancy,
            PricePerMonth = room.PricePerMonth,
            ElectricityPricePerUnit = room.ElectricityPricePerUnit,
            WaterPricePerUnit = room.WaterPricePerUnit,
            Status = room.Status,
            Description = room.Description
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RoomFormDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _roomService.UpdateAsync(model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        if (!result.Success)
        {
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _roomService.DeleteAsync(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}

