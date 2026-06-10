using EmployeePortal.DTOS;
using EmployeePortal.Repositories;
using EmployeePortal.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Moq;

namespace EmployeePortal.Tests.Services
{
    public class AuthServiceTests
    {
        [Fact]
        public async Task Register_Should_Return_True()
        {
            // Arrange
            var repositoryMock = new Mock<IAuthRepository>();

            repositoryMock
                .Setup(x => x.GetUserByEmail(It.IsAny<string>()))
                .ReturnsAsync((EmployeePortal.Models.User?)null);

            repositoryMock
                .Setup(x => x.Register(It.IsAny<EmployeePortal.Models.User>()))
                .ReturnsAsync(1);

            var configurationMock = new Mock<IConfiguration>();

            var authService = new AuthService(
                repositoryMock.Object,
                configurationMock.Object);

            var registerDto = new RegisterDto
            {
                FullName = "Prince",
                Email = "prince@test.com",
                Password = "Password@123"
            };

            // Act
            var result = await authService.Register(registerDto);

            // Assert
            result.Should().BeTrue();
        }
        [Fact]
        public async Task check_Email_Already_Exists_Should_Throw_Exception()
        {
            // Arrange
            var repositoryMock = new Mock<IAuthRepository>();
            repositoryMock
                .Setup(x => x.GetUserByEmail(It.IsAny<string>()))
                .ReturnsAsync(new EmployeePortal.Models.User());
            var configurationMock = new Mock<IConfiguration>();
            var authService = new AuthService(
                repositoryMock.Object,
                configurationMock.Object);
            var registerDto = new RegisterDto
            {
                FullName = "Prince",
                Email = "prince@test.com",
                Password = "Password@123"
            }
            ;
            await Assert.ThrowsAsync<Exception>(
      () => authService.Register(registerDto));
        }
        [Fact]
        public async Task Login_Should_Return_Null_When_User_Not_Found()
        {
            // Arrange
            var repositoryMock = new Mock<IAuthRepository>();

            repositoryMock
                .Setup(x => x.GetUserByEmail(It.IsAny<string>()))
                .ReturnsAsync((EmployeePortal.Models.User?)null);

            var configurationMock = new Mock<IConfiguration>();

            var authService = new AuthService(
                repositoryMock.Object,
                configurationMock.Object);

            var loginDto = new LoginDto
            {
                Email = "notfound@test.com",
                Password = "Password@123"
            };

            // Act
            var result = await authService.Login(loginDto);

            // Assert
            Assert.Null(result);
        }
    }
        }