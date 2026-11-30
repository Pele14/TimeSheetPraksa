using System.ComponentModel.DataAnnotations;

namespace TimeSheet.Application.Requests.TimeEntryRequests;

public class GetTimeEntriesSummaryRequest 
{
    public required DateOnly From { get; set; }
    public required DateOnly To { get; set; }


}
