
using MediatR;
using TimeSheet.Application.Requests.ProjectRequests;
using TimeSheet.Application.Responses.ProjectResponses;

namespace TimeSheet.Application.Project.Queries.GetProjects;

public record GetProjectsQuery(GetProjectsRequest Request) : IRequest<ProjectsResponse>;