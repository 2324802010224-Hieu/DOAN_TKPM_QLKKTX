using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class ContractsController : Controller
{
    private readonly IContractService _contractService;
    private readonly IStudentService _studentService;
    private readonly IRoomService _roomService;

    public ContractsController(
        IContractService contractService,
        IStudentService studentService,
        IRoomService roomService)
    {
        _contractService = contractService;
        _studentService = studentService;
        _roomService = roomService;
    }

    public async Task<IActionResult> Index()
    {
        var contracts = await _contractService.GetAllContractsAsync();
        return View(contracts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var contract = await _contractService.GetByIdAsync(id);
        return contract is null ? NotFound() : View(contract);
    }

    public async Task<IActionResult> Assign(int? studentId)
    {
        var students = await _studentService.GetAllStudentsAsync();
        var rooms = await _roomService.GetAvailableRoomsAsync();

        ViewBag.Students = new SelectList(students, "Id", "StudentCode", studentId);
        ViewBag.Rooms = new SelectList(rooms, "Id", "RoomCode");

        return View(new AssignRoomDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(AssignRoomDto model)
    {
        if (!ModelState.IsValid)
        {
            var students = await _studentService.GetAllStudentsAsync();
            var rooms = await _roomService.GetAvailableRoomsAsync();
            ViewBag.Students = new SelectList(students, "Id", "StudentCode", model.StudentId);
            ViewBag.Rooms = new SelectList(rooms, "Id", "RoomCode", model.RoomId);
            return View(model);
        }

        var result = await _contractService.AssignStudentToRoomAsync(model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!result.Success)
        {
            var students = await _studentService.GetAllStudentsAsync();
            var rooms = await _roomService.GetAvailableRoomsAsync();
            ViewBag.Students = new SelectList(students, "Id", "StudentCode", model.StudentId);
            ViewBag.Rooms = new SelectList(rooms, "Id", "RoomCode", model.RoomId);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, string? note)
    {
        var result = await _contractService.ApprovePendingContractAsync(id, note);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}

