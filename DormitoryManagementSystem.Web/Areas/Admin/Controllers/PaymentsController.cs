using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Utilities.Extensions;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class PaymentsController : Controller
{
    private readonly IInvoiceService _invoiceService;

    public PaymentsController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _invoiceService.GetAllAsync();
        return View(invoices);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(PaymentConfirmDto model)
    {
        var result = await _invoiceService.ConfirmPaymentAsync(model, User.GetUserId());
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}

