namespace TimeSheet.Application.Responses.TimeEntryResponse;

public class DaySummaryResponse
{
    public DateOnly Date { get; set; }
    public double TotalHours { get; set; }

}