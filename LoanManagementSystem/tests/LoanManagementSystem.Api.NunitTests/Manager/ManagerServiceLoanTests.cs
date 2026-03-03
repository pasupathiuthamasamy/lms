using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ErrorOr;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Api.Services.Implementations;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Manager;
using LoanManagementSystem.Core.Enums;
using Microsoft.AspNetCore.Hosting;
using Moq;
using NUnit.Framework;

namespace LoanManagementSystem.Api.NunitTests.Manager
{
    [TestFixture]
    public class ManagerServiceLoanTests
    {
        private ManagerService _service;

        private Mock<IDashboardRepository> _dashboardRepoMock;
        private Mock<IManagerKycRepository> _kycRepoMock;
        private Mock<IManagerRepository> _managerRepoMock;
        private Mock<ILoanRepository> _loanRepoMock;
        private Mock<IPaymentService> _paymentServiceMock;
        private Mock<IWebHostEnvironment> _envMock;

        private Guid _loanId;
        private Guid _managerId;

        #region Setup

        [SetUp]
        public void Setup()
        {
            _dashboardRepoMock = new Mock<IDashboardRepository>();
            _kycRepoMock = new Mock<IManagerKycRepository>();
            _managerRepoMock = new Mock<IManagerRepository>();
            _loanRepoMock = new Mock<ILoanRepository>();
            _paymentServiceMock = new Mock<IPaymentService>();
            _envMock = new Mock<IWebHostEnvironment>();

            _service = new ManagerService(
                _dashboardRepoMock.Object,
                _kycRepoMock.Object,
                _managerRepoMock.Object,
                _loanRepoMock.Object,
                _envMock.Object,
                _paymentServiceMock.Object
            );

            _loanId = Guid.NewGuid();
            _managerId = Guid.NewGuid();
        }

        #endregion


        [Test]
        public async Task ApproveLoanAsync_ShouldReturnNotFound_WhenLoanDoesNotExist()
        {
            _managerRepoMock.Setup(x => x.GetLoanByIdAsync(_loanId)).ReturnsAsync((Loan?)null);

            var result = await _service.ApproveLoanAsync(
                _loanId,
                _managerId,
                new LoanApproveDto { EmiStartDate = DateTime.UtcNow }
            );

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("Loan.NotFound"));
        }

        [Test]
        public async Task ApproveLoanAsync_ShouldReturnConflict_WhenAlreadyApproved()
        {
            var loan = new Loan { LoanId = _loanId, LoanStatus = LoanStatus.Approved };

            _managerRepoMock.Setup(x => x.GetLoanByIdAsync(_loanId)).ReturnsAsync(loan);

            var result = await _service.ApproveLoanAsync(
                _loanId,
                _managerId,
                new LoanApproveDto { EmiStartDate = DateTime.UtcNow }
            );

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("Loan.AlreadyApproved"));
        }

        [Test]
        public async Task ApproveLoanAsync_ShouldReturnConflict_WhenDocumentsNotVerified()
        {
            var loan = new Loan { LoanId = _loanId, LoanStatus = LoanStatus.Applied };

            var documents = new List<Document>
            {
                new Document { VerificationStatus = VerificationStatus.PendingApproval },
            };

            _managerRepoMock.Setup(x => x.GetLoanByIdAsync(_loanId)).ReturnsAsync(loan);

            _managerRepoMock
                .Setup(x => x.GetDocumentsByLoanIdAsync(_loanId))
                .ReturnsAsync(documents);

            var result = await _service.ApproveLoanAsync(
                _loanId,
                _managerId,
                new LoanApproveDto { EmiStartDate = DateTime.UtcNow }
            );

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("Loan.DocumentsNotVerified"));
        }

        [Test]
        public async Task ApproveLoanAsync_ShouldReturnSuccess_WhenValid()
        {
            var loan = new Loan { LoanId = _loanId, LoanStatus = LoanStatus.Applied };

            var documents = new List<Document>
            {
                new Document { VerificationStatus = VerificationStatus.Approved },
            };

            _managerRepoMock.Setup(x => x.GetLoanByIdAsync(_loanId)).ReturnsAsync(loan);

            _managerRepoMock
                .Setup(x => x.GetDocumentsByLoanIdAsync(_loanId))
                .ReturnsAsync(documents);

            _managerRepoMock
                .Setup(x => x.UpdateAsync(It.IsAny<Loan>()))
                .Returns(Task.CompletedTask);

            _loanRepoMock
                .Setup(x => x.UpdateLoanStatusAsync(_loanId, LoanStatus.Approved))
                .ReturnsAsync(true);

            _paymentServiceMock
                .Setup(x => x.GenerateEmiAsync(_loanId, It.IsAny<DateTime>()))
                .ReturnsAsync("EMI generated");

            var result = await _service.ApproveLoanAsync(
                _loanId,
                _managerId,
                new LoanApproveDto { EmiStartDate = DateTime.UtcNow }
            );

            Assert.That(result.IsError, Is.False);
            Assert.That(result.Value, Is.EqualTo("Loan approved and EMI generated successfully."));
        }

        [Test]
        public async Task ApproveKycAsync_ShouldReturnSuccess()
        {
            _kycRepoMock
                .Setup(x => x.ApproveKyc(_loanId, _managerId))
                .ReturnsAsync("KYC approved successfully");

            var result = await _service.ApproveKycAsync(_loanId, _managerId);

            Assert.That(result.IsError, Is.False);
            Assert.That(result.Value, Is.EqualTo("KYC approved successfully"));
        }

        [Test]
        public async Task ApproveKycAsync_ShouldReturnError_WhenRepositoryFails()
        {
            _kycRepoMock
                .Setup(x => x.ApproveKyc(_loanId, _managerId))
                .ReturnsAsync(Error.Failure("Kyc.Failed", "Failed"));

            var result = await _service.ApproveKycAsync(_loanId, _managerId);

            Assert.That(result.IsError, Is.True);
            Assert.That(result.FirstError.Code, Is.EqualTo("Kyc.Failed"));
        }
    }
}
