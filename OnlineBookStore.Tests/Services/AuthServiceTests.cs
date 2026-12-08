using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using OnlineBookStore.Business.Common;
using OnlineBookStore.Business.DTOs.Auth;
using OnlineBookStore.Business.Services;
using OnlineBookStore.Domain.Constants;
using OnlineBookStore.Domain.Entities;

namespace OnlineBookStore.Tests.Services;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_WithValidInput_AssignsCustomerRoleAndReturnsToken()
    {
        // Arrange
        var userManagerMock = CreateUserManagerMock();
        var tokenGeneratorMock = new Mock<IJwtTokenGenerator>();

        userManagerMock
            .Setup(x => x.FindByEmailAsync("newuser@test.az"))
            .ReturnsAsync((ApplicationUser?)null);

        userManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Customer123"))
            .ReturnsAsync(IdentityResult.Success);

        userManagerMock
            .Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), AppRoles.Customer))
            .ReturnsAsync(IdentityResult.Success);

        var expectedExpiresAt = DateTime.UtcNow.AddMinutes(60);
        tokenGeneratorMock
            .Setup(x => x.GenerateToken(
                It.IsAny<ApplicationUser>(),
                It.Is<IList<string>>(r => r.Contains(AppRoles.Customer))))
            .Returns(new JwtTokenResult("fake-jwt-token", expectedExpiresAt));

        var authService = new AuthService(userManagerMock.Object, tokenGeneratorMock.Object);
        var dto = new RegisterDto
        {
            FullName = "Yeni İstifadəçi",
            Email = "newuser@test.az",
            Password = "Customer123"
        };

        // Act
        var result = await authService.RegisterAsync(dto);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Data!.Role.Should().Be(AppRoles.Customer);
        result.Data.Token.Should().Be("fake-jwt-token");
        userManagerMock.Verify(
            x => x.AddToRoleAsync(It.Is<ApplicationUser>(u => u.Email == "newuser@test.az"), AppRoles.Customer),
            Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsUnauthorized()
    {
        // Arrange
        var userManagerMock = CreateUserManagerMock();
        var tokenGeneratorMock = new Mock<IJwtTokenGenerator>();
        var existingUser = new ApplicationUser
        {
            Id = "user-1",
            Email = "user@test.az",
            UserName = "user@test.az",
            FullName = "Test User"
        };

        userManagerMock.Setup(x => x.FindByEmailAsync("user@test.az")).ReturnsAsync(existingUser);
        userManagerMock.Setup(x => x.CheckPasswordAsync(existingUser, "WrongPass123")).ReturnsAsync(false);

        var authService = new AuthService(userManagerMock.Object, tokenGeneratorMock.Object);

        // Act
        var result = await authService.LoginAsync(new LoginDto
        {
            Email = "user@test.az",
            Password = "WrongPass123"
        });

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(ServiceErrorType.Unauthorized);
        result.ErrorMessage.Should().Be("Email və ya parol yanlışdır.");
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!, null!, null!, null!, null!, null!, null!, null!);
    }
}
