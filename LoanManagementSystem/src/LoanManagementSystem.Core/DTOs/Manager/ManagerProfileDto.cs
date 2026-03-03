using LoanManagementSystem.Core.Enums;

namespace LoanManagementSystem.Core.DTOs.Manager
{
    public class ManagerProfileDto
    {
        public string Name { get; set; }
        public UserRole Role { get; set; }
        public string Branch { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string EmployeeId { get; set; }
        public string Joined { get; set; }
        public string ProfileImageUrl{get;set;}
        public int Approved { get; set; }
        public int Rejected { get; set; }
        public int Pending { get; set; }

        public int Customers { get; set; }
        public int ActiveLoans { get; set; }
        public int Overdue { get; set; }
        public string Amount { get; set; }
    }
}
