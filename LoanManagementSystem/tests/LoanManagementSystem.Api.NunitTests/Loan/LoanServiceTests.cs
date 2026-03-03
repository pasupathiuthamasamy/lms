using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services;
using LoanManagementSystem.Core.DTOs.Loan;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace LoanManagementSystem.Tests.Services
{
    [TestFixture]
    public class LoanServiceTests
    {
        private LoanService _loanService;

        private AppDbContext _context;
        private Mock<ILoanRepository> _loanRepositoryMock;
        private Mock<ILoanTypeRepository> _loanTypeRepositoryMock;
        private Mock<IUserRepository> _userRepositoryMock;
        private Mock<IWebHostEnvironment> _envMock;

        private Guid _userId;
        private Guid _loanTypeId;

        #region Setup


        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .ConfigureWarnings(w =>
                    w.Ignore(
                        Microsoft
                            .EntityFrameworkCore
                            .Diagnostics
                            .InMemoryEventId
                            .TransactionIgnoredWarning
                    )
                )
                .Options;

            _context = new AppDbContext(options);

            _loanRepositoryMock = new Mock<ILoanRepository>();
            _loanTypeRepositoryMock = new Mock<ILoanTypeRepository>();
            _userRepositoryMock = new Mock<IUserRepository>();
            _envMock = new Mock<IWebHostEnvironment>();

            _envMock.Setup(x => x.WebRootPath).Returns(Directory.GetCurrentDirectory());

            _loanService = new LoanService(
                _context,
                _envMock.Object,
                _loanRepositoryMock.Object,
                _loanTypeRepositoryMock.Object,
                _userRepositoryMock.Object
            );

            _userId = Guid.NewGuid();
            _loanTypeId = Guid.NewGuid();
        }

        [TearDown]
        public void TearDown()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #endregion

        #region Tests

        [Test]
        public async Task SubmitLoanAsync_ShouldReturnNotFound_WhenUserDoesNotExist()
        {
            var request = new SubmitLoanApplicationRequest { UserId = _userId };

            _userRepositoryMock.Setup(x => x.GetByIdAsync(_userId)).ReturnsAsync((User?)null);

            var result = await _loanService.SubmitLoanAsync(request);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("User.NotFound"));
        }

        [Test]
        public async Task SubmitLoanAsync_ShouldReturnValidation_WhenKycNotCompleted()
        {
            var user = new User { User_Id = _userId, IsKycCompleted = false };

            _userRepositoryMock.Setup(x => x.GetByIdAsync(_userId)).ReturnsAsync(user);

            var request = new SubmitLoanApplicationRequest { UserId = _userId };

            var result = await _loanService.SubmitLoanAsync(request);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("User.KycIncomplete"));
        }

        [Test]
        public async Task SubmitLoanAsync_ShouldReturnValidation_WhenCreditScoreLow()
        {
            var user = new User { User_Id = _userId, IsKycCompleted = true };

            _userRepositoryMock.Setup(x => x.GetByIdAsync(_userId)).ReturnsAsync(user);

            _loanRepositoryMock.Setup(x => x.HasActiveNpaAsync(_userId)).ReturnsAsync(false);

            _context.CreditScores.Add(new CreditScore { UserId = _userId, Cibil_Score = 550 });

            await _context.SaveChangesAsync();

            var request = new SubmitLoanApplicationRequest { UserId = _userId };

            var result = await _loanService.SubmitLoanAsync(request);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("User.CreditScoreLow"));
        }

        [Test]
        public async Task SubmitLoanAsync_ShouldReturnValidation_WhenActiveLoanLimitReached()
        {
            var user = new User { User_Id = _userId, IsKycCompleted = true };

            _userRepositoryMock.Setup(x => x.GetByIdAsync(_userId)).ReturnsAsync(user);

            _loanRepositoryMock.Setup(x => x.HasActiveNpaAsync(_userId)).ReturnsAsync(false);

            _context.CreditScores.Add(new CreditScore { UserId = _userId, Cibil_Score = 700 });

            await _context.SaveChangesAsync();

            var loanType = new LoanType
            {
                LoanTypeId = _loanTypeId,
                Interest = 10,
                LoanName = "Personal Loan",
            };

            _loanTypeRepositoryMock.Setup(x => x.GetByIdAsync(_loanTypeId)).ReturnsAsync(loanType);

            _userRepositoryMock.Setup(x => x.GetActiveLoanCountAsync(_userId)).ReturnsAsync(2);

            var request = new SubmitLoanApplicationRequest
            {
                UserId = _userId,
                LoanTypeId = _loanTypeId,
            };

            var result = await _loanService.SubmitLoanAsync(request);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("Loan.ActiveLoanLimitReached"));
        }

        [Test]
        public async Task SubmitLoanAsync_ShouldReturnSuccess_WhenValidRequest()
        {
            var user = new User { User_Id = _userId, IsKycCompleted = true };

            _userRepositoryMock.Setup(x => x.GetByIdAsync(_userId)).ReturnsAsync(user);

            _loanRepositoryMock.Setup(x => x.HasActiveNpaAsync(_userId)).ReturnsAsync(false);

            _context.CreditScores.Add(new CreditScore { UserId = _userId, Cibil_Score = 750 });

            await _context.SaveChangesAsync();

            var loanType = new LoanType
            {
                LoanTypeId = _loanTypeId,
                Interest = 10,
                LoanName = "Personal Loan",
            };

            _loanTypeRepositoryMock.Setup(x => x.GetByIdAsync(_loanTypeId)).ReturnsAsync(loanType);

            _userRepositoryMock.Setup(x => x.GetActiveLoanCountAsync(_userId)).ReturnsAsync(0);

            _userRepositoryMock
                .Setup(x => x.HasActiveLoanByTypeAsync(_userId, _loanTypeId))
                .ReturnsAsync(false);

            _loanRepositoryMock
                .Setup(x => x.AddLoanAsync(It.IsAny<Loan>()))
                .Returns(Task.CompletedTask);

            var request = new SubmitLoanApplicationRequest
            {
                UserId = _userId,
                LoanTypeId = _loanTypeId,
                PrincipalAmount = 100000,
                TenureMonths = 12,
                Documents = new List<UploadLoanDocumentDto>(),
            };

            var result = await _loanService.SubmitLoanAsync(request);

            Assert.That(result.IsError, Is.False);
            Assert.That(result.Value, Is.EqualTo("Loan application submitted successfully."));
        }

        #endregion
    }
}
