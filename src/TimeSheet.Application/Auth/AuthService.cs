using FluentValidation;
using Microsoft.Extensions.Logging;
using TimeSheet.Application.Common.Exceptions;
using TimeSheet.Application.Requests.AuthRequests;
using TimeSheet.Application.Responses.AuthResponses;
using TimeSheet.Core.Repositories;
using TimeSheet.Core.Security;

namespace TimeSheet.Application.Auth;

public class AuthService : IAuthService
{

    private readonly ITokenService TokenService;
    private readonly IPasswordHasher PasswordHasher;
    private readonly IValidator<LoginRequest> LoginValidator;
    private readonly IValidator<ChangePasswordRequest> ChangePasswordValidator;
    private readonly ITeamMemberRepository TeamMemberRepository;
    private readonly ILogger<AuthService> _logger;
    public AuthService(ITokenService tokenService, IPasswordHasher passwordHasher, ITeamMemberRepository tm, IValidator<LoginRequest> lv, IValidator<ChangePasswordRequest> cpv, ILogger<AuthService> logger)
    {
        TokenService = tokenService;
        PasswordHasher = passwordHasher;
        TeamMemberRepository = tm;
        LoginValidator = lv;
        ChangePasswordValidator = cpv;
        _logger = logger;
    }


    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        await LoginValidator.ValidateAndThrowAsync(request);
        var email = request.Email.Trim().ToLowerInvariant();
        var entity = await TeamMemberRepository.GetByEmailAsync(email);
        if (entity is null)
        {
            _logger.LogWarning("Failed login attempt for {Email}", email);
            throw new UnauthorizedException("Wrong email");

        }
        else if (!PasswordHasher.Verify(request.Password, entity.PasswordHash))
        {
            _logger.LogWarning("Failed login attempt for {Email}", email);
            throw new UnauthorizedException("Wrong password");

        }
        else if (entity.Status != MemberStatus.Active)
        { 
            _logger.LogWarning("Inactive user {UserId} tried to log in", entity.Id);
            throw new ForbiddenException("Your account is inactive");
        }
        
        _logger.LogInformation("User {UserId} logged in", entity.Id);
        var token = TokenService.GenerateToken(entity.Id, entity.Role.ToString());
        return new LoginResponse
        {
            Token = token,
            Id = entity.Id,
            Name = entity.Name,
            Email = entity.Email,
            Role = entity.Role
        };

    }

    public async Task ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        await ChangePasswordValidator.ValidateAndThrowAsync(request);
       
        var member = await TeamMemberRepository.GetByIdAsync(userId)
            ?? throw new NotFoundException("TeamMember not found");
       
        if (!PasswordHasher.Verify(request.CurrentPassword, member.PasswordHash))
          {
            _logger.LogWarning("User {UserId} entered wrong password", userId);
            throw new BadRequestException("Current password is incorect");
          }
       
        _logger.LogInformation("User {UserId} changed password", userId);
        member.ChangePassword(PasswordHasher.Hash(request.NewPassword));
        await TeamMemberRepository.UpdatePasswordAsync(member.Id, member.PasswordHash);
    }

    public async Task<string> GetUserAsync(string username)
    {

        return "";
    }


}