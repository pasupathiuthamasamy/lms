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
using LoanManagementSystem.Api.Models;
namespace LoanManagementSystem.Api.NunitTests.Kyc.KycServiceTests
{
    [TestFixture]
    public class SubmitKycAsyncTests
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
                .ConfigureWarnings(w => 
                    w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
                .Options;


            _context = new AppDbContext(options);

            _envMock.Setup(e => e.WebRootPath).Returns("wwwroot");

            _service = new KycService(
                _userRepoMock.Object,
                _kycRepoMock.Object,
                _envMock.Object,
                _context);
        }

        [Test]
        public async Task SubmitKycAsync_Should_Throw_When_User_Not_Found()
        {
           
            var request = new SubmitKycRequest
            {
                UserId = Guid.NewGuid()
            };

            _userRepoMock
                .Setup(x => x.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Api.Models.User)null);

            
            Func<Task> act = async () => await _service.SubmitKycAsync(request);

            
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("User not found");
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

    }
}
