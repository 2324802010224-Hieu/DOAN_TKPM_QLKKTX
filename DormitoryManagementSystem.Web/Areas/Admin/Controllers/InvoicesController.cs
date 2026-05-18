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
public class InvoicesController : Controller
{
    private readonly IInvoiceService _invoiceService;
    private readonly IContractService _contractService;

    public InvoicesController(IInvoiceService invoiceService, IContractService contractService)
    {
        _invoiceService = invoiceService;
        _contractService = contractService;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _invoiceService.GetAllAsync();
        return View(invoices);
    }

    public async Task<IActionResult> Details(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);
        return invoice is null ? NotFound() : View(invoice);
    }

    public async Task<IActionResult> Create()
    {
        var contracts = (await _contractService.GetAllContractsAsync())
            .Where(x => x.Status == ContractStatus.Active)
            .ToList();
        ViewBag.Contracts = new SelectList(contracts, "Id", "ContractNumber");

        return View(new InvoiceCreateDto
        {
            BillingMonth = DateTime.Today.Month,
            BillingYear = DateTime.Today.Year
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InvoiceCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            var contracts = (await _contractService.GetAllContractsAsync())
                .Where(x => x.Status == ContractStatus.Active)
                .ToList();
            ViewBag.Contracts = new SelectList(contracts, "Id", "ContractNumber", model.ContractId);
            return View(model);
        }

        var result = await _invoiceService.CreateMonthlyInvoiceAsync(model);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;

        if (!result.Success)
        {
            var contracts = (await _contractService.GetAllContractsAsync())
                .Where(x => x.Status == ContractStatus.Active)
                .ToList();
            ViewBag.Contracts = new SelectList(contracts, "Id", "ContractNumber", model.ContractId);
            return View(model);
        }

        return RedirectToAction(nameof(Index));
    }
}

