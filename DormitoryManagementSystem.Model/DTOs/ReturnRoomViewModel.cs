using DormitoryManagementSystem.Model.Models;

namespace DormitoryManagementSystem.Model.DTOs;

public class ReturnRoomViewModel
{
    public Contract? Contract { get; set; }

    public ReturnRoomDto Form { get; set; } = new();

    public List<ReturnRoomConditionDto> Conditions { get; set; } = new();

    public bool CanReturn => Conditions.All(x => x.IsSatisfied);
}

public class ReturnRoomConditionDto
{
    public string Label { get; set; } = string.Empty;

    public bool IsSatisfied { get; set; }

    public string Detail { get; set; } = string.Empty;
}
