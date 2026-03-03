using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.Enums.Filters;

namespace LoanManagementSystem.Core.DTOs.Manager;

public class LoanListFilterDto
{
    public string? SearchTerm { get; set; }
    public LoanStatus? LoanStatus { get; set; } = default;
    public LoanSortBy? SortBy { get; set; } = default;
    public bool SortDescending { get; set; } = true;
}
