using System.Runtime.CompilerServices;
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
        context.WithMemberExisting()
               .WithCurrentPasswordCorrect();

        await context.Service.ChangePasswordAsync(context.userId, context.CreateRequest());

        context.TeamMemberRepositoryMock.Verify(r => r.UpdatePasswordAsync(
                context.userId, ChangePasswordTestContext.NewHash), Times.Once);
    }

    [Test]
    public void ChangePassword_MemberNotFound()
    {
        context.WithMemberNotFound();

        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Service.ChangePasswordAsync(context.userId, context.CreateRequest()));

        context.VerifyPasswordNotUpdated();
    }

    [Test]
    public void ChangePassword_WrongCurrentPassword()
    {
        context.WithMemberExisting()
               .WithCurrentPasswordWrong();

        Assert.ThrowsAsync<BadRequestException>(() =>
            context.Service.ChangePasswordAsync(context.userId, context.CreateRequest()));

        context.VerifyPasswordNotUpdated();
    }

    [Test]
    public void ChangePassword_Same()
    {
        context.WithMemberExisting()
               .WithCurrentPasswordCorrect();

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
            new ChangePasswordValidator());
    }

    public ChangePasswordRequest CreateRequest()
    {
        return new ChangePasswordRequest
        {
            CurrentPassword = CurrentPassword,
            NewPassword = NewPassword
        };
    }

    public ChangePasswordTestContext WithMemberExisting()
    {
        TeamMemberRepositoryMock
            .Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync(new TeamMemberModel(userId, "Aleksa", "aleksa", "aleksa.pele03@gmail.com", CurrentHash, 40, Role.Admin, MemberStatus.Active));
        return this;
    }
    public ChangePasswordTestContext WithMemberNotFound()
    {
        TeamMemberRepositoryMock
            .Setup(r => r.GetByIdAsync(userId))
            .ReturnsAsync((TeamMemberModel?)null);
        return this;
    }

    public ChangePasswordTestContext WithCurrentPasswordCorrect()
    {
        PasswordHasherMock
            .Setup(h => h.Verify(CurrentPassword, CurrentHash))
            .Returns(true);
        return this;
    }

    public ChangePasswordTestContext WithCurrentPasswordWrong()
    {
        PasswordHasherMock
            .Setup(h => h.Verify(CurrentPassword, CurrentHash))
            .Returns(false);
        return this;
    }

    public void VerifyPasswordNotUpdated()
    {
        TeamMemberRepositoryMock.Verify(r => r.UpdatePasswordAsync(It.IsAny<Guid>(), It.IsAny<string>()), Times.Never);
    }

}