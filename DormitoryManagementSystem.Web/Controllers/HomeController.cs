using System.Diagnostics;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryManagementSystem.Web.Controllers;

public class HomeController : Controller
{
    private readonly IRoomService _roomService;

    public HomeController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    public async Task<IActionResult> Index()
    {
        var allRooms = await _roomService.GetAllRoomsAsync();
        var availableRooms = allRooms.Where(x => x.CurrentOccupancy < x.Capacity).Take(6).ToList();

        ViewBag.TotalRooms = allRooms.Count;
        ViewBag.AvailableRooms = allRooms.Count(x => x.CurrentOccupancy < x.Capacity);
        ViewBag.TotalBeds = allRooms.Sum(x => x.Capacity);
        ViewBag.CurrentOccupancy = allRooms.Sum(x => x.CurrentOccupancy);

        return View(availableRooms);
    }

    public IActionResult About()
    {
        return View();
    }

    public async Task<IActionResult> Rooms()
    {
        var rooms = await _roomService.GetAvailableRoomsAsync();
        return View(rooms);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

