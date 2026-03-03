namespace LoanManagementSystem.Core.DTOs.Payment ;
public class PayEmiRequestDto
{
    public Guid LoanId { get; set; }
    public Guid ScheduleId { get; set; }
}
