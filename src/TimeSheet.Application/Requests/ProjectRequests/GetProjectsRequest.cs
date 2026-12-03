namespace TimeSheet.Application.Requests.ProjectRequests;


public class GetProjectsRequest
{
    public bool IncludeInactive { get; set; }
    public Guid? ClientId { get; set; }

    public Guid? LeadId { get; set; }


}