using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class AccountsController : Controller
{
    private readonly IAccountService _accountService;
    private readonly UserManager<User> _userManager;

    public AccountsController(IAccountService accountService, UserManager<User> userManager)
    {
        _accountService = accountService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _accountService.GetAccountsAsync();
        var roleMap = new Dictionary<int, string>();

        foreach (var user in users)
        {
            roleMap[user.Id] = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? string.Empty;
        }

        ViewBag.RoleMap = roleMap;
        return View(users);
    }

    public IActionResult Create()
    {
        ViewBag.Roles = new SelectList(new[]
        {
            RoleNames.Admin,
            RoleNames.Student
        });

        return View(new AccountCreateDto { RoleName = RoleNames.Student });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AccountCreateDto model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Roles = new SelectList(new[] { RoleNames.Admin, RoleNames.Student }, model.RoleName);
            return View(model);
        }

        var result = await _accountService.CreateAccountAsync(model);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.Roles = new SelectList(new[] { RoleNames.Admin, RoleNames.Student }, model.RoleName);
            return View(model);
        }

        TempData["SuccessMessage"] = "Tạo tài khoản thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var success = await _accountService.ToggleStatusAsync(id);
        TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
            ? "Cập nhật trạng thái tài khoản thành công."
            : "Không tìm thấy tài khoản.";

        return RedirectToAction(nameof(Index));
    }
}

