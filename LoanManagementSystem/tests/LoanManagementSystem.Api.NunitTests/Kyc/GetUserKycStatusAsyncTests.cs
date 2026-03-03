using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using LoanManagementSystem.Api.Services;
using LoanManagementSystem.Api.Repositories.Interfaces;
using LoanManagementSystem.Core.Enums;
using LoanManagementSystem.Core.DTOs.Kyc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using LoanManagementSystem.Api.Data;

namespace LoanManagementSystem.Api.NunitTests.Kyc.KycServiceTests
{
    [TestFixture]
    public class GetUserKycStatusAsyncTests
    {
        private Mock<IUserRepository> _userRepoMock;
        private Mock<IKycDetailsRepository> _kycRepoMock;
        private Mock<IWebHostEnvironment> _envMock;
        private AppDbContext _context;
        private KycService _service;

        [SetUp]
        public void Setup()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _kycRepoMock = new Mock<IKycDetailsRepository>();
            _envMock = new Mock<IWebHostEnvironment>();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);

            _service = new KycService(
                _userRepoMock.Object,
                _kycRepoMock.Object,
                _envMock.Object,
                _context);
        }

        [Test]
        public async Task Should_Return_Pending_When_No_Kyc_Exists()
        {
            var userId = Guid.NewGuid();

            _kycRepoMock
                .Setup(x => x.GetKycByUserIdAsync(userId))
                .ReturnsAsync((Api.Models.KycDetails)null);

            _userRepoMock
                .Setup(x => x.GetByIdAsync(userId))
                .ReturnsAsync(new Api.Models.User
                {
                    KycStatus = KycStatus.Pending
                });

            var result = await _service.GetUserKycStatusAsync(userId);

            result.Should().NotBeNull();
            result.KycStatus.Should().Be(KycStatus.Pending);
            result.Remarks.Should().BeNull();
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

    }
}
