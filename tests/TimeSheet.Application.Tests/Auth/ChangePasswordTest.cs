using System.Runtime.CompilerServices;
using Castle.Core.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Timesheet.Domain.Entities;
using TimeSheet.Application.Auth;
using TimeSheet.Application.Common.Exceptions;
using TimeSheet.Application.Requests.AuthRequests;
using TimeSheet.Application.Validators.AuthValidators;
using TimeSheet.Core.Repositories;
using TimeSheet.Core.Security;


namespace TimeSheet.Application.Tests.Auth;

[TestFixture]
public class ChangePasswordTest
{
    private ChangePasswordTestContext context = null!;

    [SetUp]
    public void SetUp()
    {
        context = new ChangePasswordTestContext();
    }

    [Test]
    public async Task ChangePassword_Valid()
    {
        context.WithMember(exists: true)
               .WithCurrentPassword(isCorrect: true);

        await context.Service.ChangePasswordAsync(context.userId, context.CreateRequest());

        context.TeamMemberRepositoryMock.Verify(r => r.UpdatePasswordAsync(
                context.userId, ChangePasswordTestContext.NewHash), Times.Once);
    }

    [Test]
    public void ChangePassword_MemberNotFound()
    {
        context.WithMember(exists: false);

        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Service.ChangePasswordAsync(context.userId, context.CreateRequest()));

        context.VerifyPasswordNotUpdated();
    }

    [Test]
    public void ChangePassword_WrongCurrentPassword()
    {
        context.WithMember(exists: true)
               .WithCurrentPassword(isCorrect: false);

        Assert.ThrowsAsync<BadRequestException>(() =>
            context.Service.ChangePasswordAsync(context.userId, context.CreateRequest()));

        context.VerifyPasswordNotUpdated();
    }

    [Test]
    public void ChangePassword_Same()
    {
        context.WithMember(exists: true)
               .WithCurrentPassword(isCorrect: true);

        var request = new ChangePasswordRequest
        {
            CurrentPassword = ChangePasswordTestContext.CurrentPassword,
            NewPassword = ChangePasswordTestContext.CurrentPassword
        };

        Assert.ThrowsAsync<FluentValidation.ValidationException>(() =>
            context.Service.ChangePasswordAsync(context.userId, request));

        context.VerifyPasswordNotUpdated();

    }


}
public class ChangePasswordTestContext
{
    public const string CurrentPassword = "Old12345";
    public const string NewPassword = "New12345";
    public const string CurrentHash = "current-hash";
    public const string NewHash = "new-hash";

    public Guid userId { get; } = Guid.NewGuid();

    public Mock<ITeamMemberRepository> TeamMemberRepositoryMock { get; } = new();
    public Mock<IPasswordHasher> PasswordHasherMock { get; } = new();
    public Mock<ITokenService> TokenServiceMock { get; } = new();
    public AuthService Service { get; }

    public ChangePasswordTestContext()
    {
        PasswordHasherMock
            .Setup(h => h.Hash(NewPassword))
            .Returns(NewHash);
        Service = new AuthService(
            TokenServiceMock.Object,
            PasswordHasherMock.Object,
            TeamMemberRepositoryMock.Object,
            new LoginValidator(),
            new ChangePasswordValidator(),
            NullLogger<AuthService>.Instance);
    }

    public ChangePasswordRequest CreateRequest()
    {
        return new ChangePasswordRequest
        {
            CurrentPassword = CurrentPassword,
            NewPassword = NewPassword
        };
    }

    public ChangePasswordTestContext WithMember(bool exists)
    {   
        var member = exists
            ? new TeamMemberModel(userId, "Aleksa", "aleksa", "aleksa.pele03@gmail.com", CurrentHash, 40, Role.Admin, MemberStatus.Active)
            : null;

        TeamMemberRepositoryMock
            .Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(member);
        return this;
    }

    public ChangePasswordTestContext WithCurrentPassword(bool isCorrect)
    {
        PasswordHasherMock
            .Setup(h => h.Verify(CurrentPassword, CurrentHash))
            .Returns(isCorrect);
        return this;
    }


    public void VerifyPasswordNotUpdated()
    {
        TeamMemberRepositoryMock.Verify(r => r.UpdatePasswordAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

}