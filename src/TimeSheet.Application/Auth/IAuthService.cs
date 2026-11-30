using TimeSheet.Application.Requests.AuthRequests;
using TimeSheet.Application.Responses.AuthResponses;

namespace TimeSheet.Application.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest dto);

    Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request);

    Task<string> GetUserAsync(string username);


}