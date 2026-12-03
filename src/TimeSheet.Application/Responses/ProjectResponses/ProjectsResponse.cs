
using TimeSheet.Application.Requests.ProjectResponses;

namespace TimeSheet.Application.Responses.ProjectResponses;


public class ProjectsResponse
{
    public required List<ProjectResponse> Projects { get; set; }

}