namespace TimeSheet.Core.Security;


public interface ICurrentUserService
{
    Guid UserId { get; }
}