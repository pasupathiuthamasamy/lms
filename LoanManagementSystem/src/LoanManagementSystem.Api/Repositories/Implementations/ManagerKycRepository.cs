using ErrorOr;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.DTOs.User;
using LoanManagementSystem.Core.Enums;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace LoanManagementSystem.Api.Repositories.Implementations
{
    public class ManagerKycRepository : IManagerKycRepository
    {
        private readonly AppDbContext context;
        public ManagerKycRepository(AppDbContext _context)
        {
            context=_context;
        }

    public async Task<ErrorOr<UserLoanDetailsDto>> AllCustomerLoans(Guid id)
{
    var loans = await context.Loans
        .Where(l => l.UserId == id)
        .Select(l => new LoanDetailsDto
        {
            LoanId = l.LoanId,
            LoanType = l.LoanType.LoanName,
            LoanStatus = l.LoanStatus
        })
        .ToListAsync();

    if (!loans.Any())
        return Error.NotFound("Loans.NotFound", "No loans found");

    return new UserLoanDetailsDto
    {
        CountOfActiveLoans = loans.Count(l => l.LoanStatus == LoanStatus.Active),
        CountOfApprovedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Approved),
        CountOfRejectedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Rejected),
        CountOfClosedLoan = loans.Count(l => l.LoanStatus == LoanStatus.Closed),
        ListOfLoans = loans
    };
}



        public async Task<ErrorOr<string>> ApproveKyc(Guid id, Guid ManagerId)
{
    var user = await context.Users.FirstOrDefaultAsync(x => x.User_Id == id);
    var kycDetails=await context.KycDetails.Where(x=>x.UserId==id).FirstOrDefaultAsync();

    if (user == null)
        return Error.NotFound("User.NotFound", "User not found");

    var documents = await context.Documents
        .Where(x => x.UserId == id)
        .ToListAsync();

    if (!documents.Any())
        return Error.NotFound("Kyc.Documents", "no documents uploaded");

    foreach (var document in documents)
    {
        document.VerificationStatus = Core.Enums.VerificationStatus.Approved;
        document.VerifiedByManagerId = ManagerId;
        document.VerifiedAt = DateTime.UtcNow;
        document.UpdatedAt = DateTime.UtcNow;
    }

    user.KycStatus = Core.Enums.KycStatus.Approved;
    user.IsKycCompleted = true;
   
   
    int totalCount = await context.CreditScores.CountAsync();

    int creditScore;

   
    if ((totalCount + 1) % 5 == 0)
    {
        creditScore = Random.Shared.Next(300, 650);
    }
    else
    {
        creditScore = Random.Shared.Next(650, 901);
    }

    var creditDetails = await context.CreditScores
        .FirstOrDefaultAsync(x => x.UserId == id);

    if (creditDetails == null)
    {
        creditDetails = new CreditScore
        {
            CreditScoreId = Guid.NewGuid(),
            UserId = id,
            Cibil_Score = creditScore,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await context.CreditScores.AddAsync(creditDetails);
    }
    else
    {
        creditDetails.Cibil_Score = creditScore;
        creditDetails.UpdatedAt = DateTime.UtcNow;
    }
    kycDetails.KycStatus=Core.Enums.KycStatus.Approved;
    kycDetails.VerifiedByManagerId=ManagerId;
    kycDetails.VerifiedAt=DateTime.UtcNow;
    
    await context.SaveChangesAsync();

    return $"KYC Approved. Score: {creditScore}";
}


     public async Task<ErrorOr<KycDetailsDto>> GetAllKycDetailsByUserID(Guid id)
{
    var data = await (
        from u in context.Users
        join k in context.KycDetails on u.User_Id equals k.UserId
        where u.User_Id == id
        select new
        {
            u,
            k,
            docs = context.Documents
                .Where(d =>
                    d.UserId == u.User_Id
                    && (
                        d.DocumentType == DocumentType.AadhaarCard
                        || d.DocumentType == DocumentType.PanCard
                    )
                )
                .Select(d => new DocumentDto
                {
                    DocumentType = d.DocumentType,
                    DocumentUrl = d.DocumentUrl
                }).ToList()
        }
    ).FirstOrDefaultAsync();

    if (data == null)
        return Error.NotFound("Data.NotFound", "Data not found");

    return new KycDetailsDto
    {
        FullName = data.u.FullName,
        Email = data.u.Email,
        ProfileImageUrl = data.u.ProfileImageUrl,
        DateOfBirth = data.u.DateOfBirth,
        PanNumber = data.u.PanNumber,
        AadhaarNumber = data.u.AadhaarNumber,
        Address = data.u.Address,
        Place = data.u.Place,
        District = data.u.District,
        State = data.u.State,
        Pincode = data.u.Pincode,
        Phone_Number = data.u.Phone_Number,
        kycStatus = data.k.KycStatus,
        Remarks = data.k.Remarks,
        VerifiedAt = data.k.VerifiedAt,

        Documents = data.docs
    };
}


        public async Task<ErrorOr<KycStatsDto>> GetKycStats()
        {
            int approvedKyc=await context.KycDetails.CountAsync(x=>x.KycStatus==Core.Enums.KycStatus.Approved);
            int rejectedKyc=await context.KycDetails.CountAsync(x=>x.KycStatus==Core.Enums.KycStatus.Rejected);
            int pendingKyc=await context.KycDetails.CountAsync(x=>x.KycStatus==Core.Enums.KycStatus.Pending);
           var result=new KycStatsDto
           {
                ApprovedKycCount=approvedKyc,
                PendingKycCount=pendingKyc,
                RejectedKycCount=rejectedKyc
           };
           return result;
        }
        

        public async Task<ErrorOr<string>> RejectKycAsync(Guid id, Guid ManagerId, string remarks)
        {
            var user=await context.Users.FirstOrDefaultAsync(x=>x.User_Id==id);
            if(user==null)
            {
                return Error.NotFound("User.NotFound","User not found");
            }
            
            var documents=await context.Documents.Where(x=>x.UserId==id).ToListAsync();
            if(!documents.Any())
            foreach(var document in documents)
            {
                document.VerificationStatus=Core.Enums.VerificationStatus.Rejected;
                document.VerifiedByManagerId=ManagerId;
                document.VerifiedAt=DateTime.UtcNow;
                document.UpdatedAt=DateTime.UtcNow;
            }
            var kycDetails=await context.KycDetails.Where(x=>x.UserId==id).FirstOrDefaultAsync();
            var creditDetails=await context.CreditScores.Where(x=>x.UserId==id).FirstOrDefaultAsync();
            kycDetails.KycStatus=Core.Enums.KycStatus.Rejected;
            kycDetails.Remarks=remarks;
            kycDetails.VerifiedByManagerId=ManagerId;
            kycDetails.VerifiedAt=DateTime.UtcNow;  
            user.KycStatus=Core.Enums.KycStatus.Rejected;
            user.IsKycCompleted=true;
            await context.SaveChangesAsync();
            return "KYC Rejected successfully";
        }
        public async Task<ManagerProfileDto?> GetManagerProfile(Guid managerId)
{
    var manager = await context.Users
        .FirstOrDefaultAsync(x => x.User_Id == managerId);

    if (manager == null)
        return null;

    // approved and rejected counts only include loans that were acted on by this manager
    var approved = await context.Loans.CountAsync(l =>
        l.ApprovedByManagerId == managerId &&
        l.LoanStatus == LoanStatus.Approved);

    var rejected = await context.Loans.CountAsync(l =>
        l.ApprovedByManagerId == managerId &&
        l.LoanStatus == LoanStatus.Rejected);

    // pending loans are simply those currently under review (manager assignment is not set until action)
    var pending = await context.Loans.CountAsync(l =>
        l.LoanStatus == LoanStatus.UnderReview);

    var active = await context.Loans.CountAsync(l =>
        l.ApprovedByManagerId == managerId &&
        l.LoanStatus == LoanStatus.Active);

    // overdue should count only loans assigned to this manager that currently have at least one pending overdue entry
    var overdue = await context.LoanOverdues
        .Where(o => o.Status == LoanOverduePaymentStatus.Pending)
        .Join(context.RepaymentSchedules,
              overdue => overdue.RepaymentScheduleId,
              schedule => schedule.Scheduled_Id,
              (overdue, schedule) => schedule.LoanId)
        .Join(context.Loans,
              loanId => loanId,
              loan => loan.LoanId,
              (loanId, loan) => loan)
        .Where(l => l.ApprovedByManagerId == managerId)
        .Select(l => l.LoanId)
        .Distinct()
        .CountAsync();

    var amount = await context.Loans
        .Where(l =>
            l.ApprovedByManagerId == managerId
            && (
                l.LoanStatus == LoanStatus.Approved
                || l.LoanStatus == LoanStatus.Active
                || l.LoanStatus == LoanStatus.Closed
            )
        )
        .SumAsync(l => (decimal?)l.Principal_Amount);

    return new ManagerProfileDto
    {
        Name = manager.FullName,
        Role = manager.Role,
        Branch = "Bengaluru",
        Email = manager.Email,
        Phone = manager.Phone_Number,
        EmployeeId = manager.User_Id.ToString(),
        Joined = manager.CreatedAt.ToString("dd MMM yyyy"),
        ProfileImageUrl=manager.ProfileImageUrl,
        Approved = approved,
        Rejected = rejected,
        Pending = pending,

        Customers = await context.Users.CountAsync(u =>
            u.Role == UserRole.Customer),

        ActiveLoans = active,
        Overdue = overdue,
        Amount = amount.GetValueOrDefault().ToString()
    };
}
public async Task<List<ActivityDto>> GetRecentActivitiesAsync(Guid managerId)
{
    var loans = await context.Loans
        .Where(x => x.ApprovedByManagerId == managerId)
        .OrderByDescending(x => x.ApprovedAt ?? x.CreatedAt)
        .Take(4)
        .ToListAsync();   

    var activities = loans.Select(loan => new ActivityDto
    {
        Message = loan.LoanStatus switch
        {
            LoanStatus.Approved    => $"Approved loan ₹{loan.Principal_Amount:N0}",
            LoanStatus.Rejected    => $"Rejected loan ₹{loan.Principal_Amount:N0}",
            LoanStatus.UnderReview => $"Loan under review ₹{loan.Principal_Amount:N0}",
            LoanStatus.Active      => $"Activated loan ₹{loan.Principal_Amount:N0}",
            LoanStatus.Closed      => $"Closed loan ₹{loan.Principal_Amount:N0}",
            _                      => $"Updated loan ₹{loan.Principal_Amount:N0}"
        },

        Time = loan.ApprovedAt ?? loan.CreatedAt
    })
    .OrderByDescending(x => x.Time)
    .ToList();

    return activities;
}



    }
    
}
