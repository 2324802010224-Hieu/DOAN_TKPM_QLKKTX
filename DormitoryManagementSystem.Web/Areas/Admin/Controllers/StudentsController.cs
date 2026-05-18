using DormitoryManagementSystem.Model.DTOs;
using DormitoryManagementSystem.Model.Models.Constants;
using DormitoryManagementSystem.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryManagementSystem.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = RoleNames.Admin)]
public class StudentsController : Controller
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    public async Task<IActionResult> Index()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return View(students);
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        return student is null ? NotFound() : View(student);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await _studentService.GetByIdAsync(id);
        if (student is null || student.User is null)
        {
            return NotFound();
        }

        var dto = new StudentFormDto
        {
            Id = student.Id,
            UserId = student.UserId,
            StudentCode = student.StudentCode,
            FullName = student.FullName,
            PhoneNumber = student.PhoneNumber,
            Email = student.User.Email,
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
    public async Task<IActionResult> Edit(StudentFormDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _studentService.UpdateStudentAsync(model);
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
        var result = await _studentService.DeleteStudentAsync(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Message;
        return RedirectToAction(nameof(Index));
    }
}

