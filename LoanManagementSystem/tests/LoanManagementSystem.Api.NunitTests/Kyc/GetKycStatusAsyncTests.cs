using System;
using System.Threading.Tasks;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using Microsoft.AspNetCore.Mvc;
using LoanManagementSystem.Api.Controllers;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Kyc;

namespace LoanManagementSystem.Api.NunitTests.Kyc.KycControllerTests
{
    [TestFixture]
    public class GetKycStatusTests
    {
        private Mock<IKycService> _serviceMock;
        private KycController _controller;

        [SetUp]
        public void Setup()
        {
            _serviceMock = new Mock<IKycService>();
            _controller = new KycController(_serviceMock.Object);
        }

        [Test]
        public async Task Should_Return_NotFound_When_Status_Is_Null()
        {
            var userId = Guid.NewGuid();

            _serviceMock
                .Setup(x => x.GetKycStatusAsync(userId))
                .ReturnsAsync((KycStatusViewDto)null);

            var result = await _controller.GetKycStatus(userId);

            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Test]
        public async Task Should_Return_Ok_When_Status_Exists()
        {
            var userId = Guid.NewGuid();

            _serviceMock
                .Setup(x => x.GetKycStatusAsync(userId))
                .ReturnsAsync(new KycStatusViewDto());

            var result = await _controller.GetKycStatus(userId);

            result.Should().BeOfType<OkObjectResult>();
        }

    }
}
