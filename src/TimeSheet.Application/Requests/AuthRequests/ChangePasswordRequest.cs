using System.ComponentModel.DataAnnotations;

namespace TimeSheet.Application.Requests.AuthRequests;


public class ChangePasswordRequest
{
    public required string CurrentPassword { get; set; }

    [MinLength(6)]
    public required string NewPassword { get; set; }


}