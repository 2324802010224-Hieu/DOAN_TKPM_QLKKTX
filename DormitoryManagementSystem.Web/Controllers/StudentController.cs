using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Utilities.Extensions;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DormitoryManagementSystem.Web.Controllers;

[Authorize(Roles = RoleNames.Student)]
public class StudentController : Controller
{
    private readonly IStudentService _studentService;
    private readonly IContractService _contractService;
    private readonly IInvoiceService _invoiceService;
    private readonly IRequestService _requestService;
    private readonly IRoomService _roomService;

    public StudentController(
        IStudentService studentService,
        IContractService contractService,
        IInvoiceService invoiceService,
        IRequestService requestService,
        IRoomService roomService)
    {
        _studentService = studentService;
        _contractService = contractService;
        _invoiceService = invoiceService;
        _requestService = requestService;
        _roomService = roomService;
    }

    public async Task<IActionResult> Profile()
    {
        var student = await _studentService.GetByUserIdAsync(User.GetUserId());
        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }

    public async Task<IActionResult> EditProfile()
    {
        var student = await _studentService.GetByUserIdAsync(User.GetUserId());
        if (student is null)
        {
            return NotFound();
        }

        var dto = new ProfileUpdateDto
        {
            StudentId = student.Id,
            FullName = student.FullName,
            PhoneNumber = student.PhoneNumber,
            DateOfBirth = student.DateOfBirth,
            Gender = student.Gender,
            Faculty = student.Faculty,
            ClassName = student.ClassName,
            CitizenId = student.CitizenId,
            Address = student.Address,
            EmergencyContactName = student.EmergencyContactName,
            EmergencyContactPhone = student.EmergencyContactPhone
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProfile(ProfileUpdateDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _studentService.UpdateProfileAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!result.Success)
        {
            return View(model);
        }

        return RedirectToAction(nameof(Profile));
    }

    public async Task<IActionResult> MyRoom()
    {
        var activeContract = await _contractService.GetActiveContractByUserIdAsync(User.GetUserId());
        return View(new StudentMyRoomViewModel
        {
            ActiveContract = activeContract,
            AvailableRooms = await _roomService.GetAvailableRoomsAsync(),
            ReturnRoom = activeContract is null
                ? null
                : await _contractService.GetReturnRoomViewModelAsync(activeContract.Id),
            ReturnRequests = await _requestService.GetReturnRequestsByUserAsync(User.GetUserId())
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegisterRoom(StudentRoomRegistrationDto model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = GetFirstModelError("Dữ liệu đăng ký thuê phòng chưa hợp lệ.");
            return RedirectToAction(nameof(MyRoom));
        }

        var result = await _contractService.RegisterRoomAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(MyRoom));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReturnRequest(ReturnRoomDto model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = GetFirstModelError("Thông tin yêu cầu trả phòng chưa hợp lệ.");
            return RedirectToAction(nameof(MyRoom));
        }

        var result = await _requestService.CreateReturnRequestAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(MyRoom));
    }

    public async Task<IActionResult> MyInvoices()
    {
        var invoices = await _invoiceService.GetStudentInvoicesAsync(User.GetUserId());
        return View(invoices);
    }

    public async Task<IActionResult> PaymentHistory()
    {
        var payments = await _invoiceService.GetStudentPaymentsAsync(User.GetUserId());
        return View(payments);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitPayment(StudentPaymentCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = GetFirstModelError("Thông tin thanh toán chưa hợp lệ.");
            return RedirectToAction(nameof(MyInvoices));
        }

        var result = await _invoiceService.SubmitStudentPaymentAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(MyInvoices));
    }

    public async Task<IActionResult> TransferRequests()
    {
        var activeContract = await _contractService.GetActiveContractByUserIdAsync(User.GetUserId());
        var requests = await _requestService.GetTransferRequestsByUserAsync(User.GetUserId());
        var availableRooms = await _roomService.GetAvailableRoomsAsync();

        ViewBag.CurrentRoom = activeContract?.Room?.RoomCode ?? "Chưa có phòng";
        ViewBag.AvailableRooms = new SelectList(
            availableRooms.Where(x => x.Id != activeContract?.RoomId),
            "Id",
            "RoomCode");

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateTransferRequest(RoomTransferRequestCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = GetFirstModelError("Thông tin yêu cầu chuyển phòng chưa hợp lệ.");
            return RedirectToAction(nameof(TransferRequests));
        }

        var result = await _requestService.CreateTransferRequestAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(TransferRequests));
    }

    public async Task<IActionResult> RepairRequests()
    {
        var activeContract = await _contractService.GetActiveContractByUserIdAsync(User.GetUserId());
        var requests = await _requestService.GetRepairRequestsByUserAsync(User.GetUserId());

        ViewBag.CurrentRoomId = activeContract?.RoomId;
        ViewBag.CurrentRoomName = activeContract?.Room?.RoomCode ?? "Chưa có phòng";

        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRepairRequest(RepairRequestCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = GetFirstModelError("Thông tin báo hỏng chưa hợp lệ.");
            return RedirectToAction(nameof(RepairRequests));
        }

        var result = await _requestService.CreateRepairRequestAsync(User.GetUserId(), model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(RepairRequests));
    }

    private string GetFirstModelError(string fallbackMessage)
    {
        return ModelState.Values
            .SelectMany(x => x.Errors)
            .Select(x => x.ErrorMessage)
            .FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))
            ?? fallbackMessage;
    }
}

