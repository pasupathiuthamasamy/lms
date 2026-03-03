using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Repositories;
using LoanManagementSystem.Api.Models;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Core.Enums;

public class AdminReportsRepository : IAdminReportsRepository
{
    private readonly AppDbContext _context;

    public AdminReportsRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Loan>> GetAllLoansAsync() // LoanFlows + Amounts
    {
        return await _context.Loans
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<LoanType>> GetAllLoanTypesAsync() //LoanTypes
    {
        return await _context.LoanTypes
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<Payment>> GetAllPaymentsAsync() //Payments
    {
        return await _context.Payments
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<User>> GetAllCustomersAsync()
    {
        return await _context.Users
            .Where(x => x.Role == UserRole.Customer)
            .ToListAsync();
    }

    public async Task<List<KycDetails>> GetAllKycDetailsAsync()//Kyc
    {
        return await _context.KycDetails.ToListAsync();
    }



}
