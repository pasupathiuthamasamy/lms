namespace LoanManagementSystem.Core.DTOs.Common;

public class PaginationDto
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
}
