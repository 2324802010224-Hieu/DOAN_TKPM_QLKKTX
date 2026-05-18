using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Utilities.Extensions;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Model.Models.Enums;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class RequestsController : Controller
{
    private readonly IRequestService _requestService;

    public RequestsController(IRequestService requestService)
    {
        _requestService = requestService;
    }

    public async Task<IActionResult> TransferRequests()
    {
        var requests = await _requestService.GetTransferRequestsAsync();
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewTransfer(ReviewTransferRequestDto model)
    {
        var result = await _requestService.ReviewTransferRequestAsync(model, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(TransferRequests));
    }

    public async Task<IActionResult> ReturnRequests()
    {
        var requests = await _requestService.GetReturnRequestsAsync();
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewReturn(ReviewReturnRequestDto model)
    {
        var result = await _requestService.ReviewReturnRequestAsync(model, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(ReturnRequests));
    }

    public async Task<IActionResult> RepairRequests()
    {
        var requests = await _requestService.GetRepairRequestsAsync();
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewRepair(ReviewRepairRequestDto model)
    {
        var result = await _requestService.ReviewRepairRequestAsync(model, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(RepairRequests));
    }
}

