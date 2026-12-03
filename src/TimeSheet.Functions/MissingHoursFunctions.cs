
using Microsoft.Azure.Functions.Worker;
using TimeSheet.Core.Reports;
using TimeSheet.Core.Repositories;

namespace TimeSheet.Functions;

public class MissingHoursFunction
{
    private const int WorkDaysPerWeek = 5;

    private readonly ITeamMemberRepository _teamMemberRepository;
    private readonly IReportRepository _reportRepository;
    private readonly ILogger<MissingHoursFunction> _logger;

    public MissingHoursFunction(
        ITeamMemberRepository teamMemberRepository,
        IReportRepository reportRepository,
        ILogger<MissingHoursFunction> logger)
    {
        _teamMemberRepository = teamMemberRepository;
        _reportRepository = reportRepository;
        _logger = logger;
    }

    [Function(nameof(MissingHoursFunction))]
    public async Task Run([TimerTrigger("%MissingHoursSchedule%", RunOnStartup = true)] TimerInfo timer)
    {
        var date = GetPreviousWorkday(DateOnly.FromDateTime(DateTime.Now));

        var members = (await _teamMemberRepository.GetAllAsync())
            .Where(m => m.Status == MemberStatus.Active)
            .ToList();

        var entries = await _reportRepository.GetReportAsync(new ReportFilter
        {
            StartDate = date,
            EndDate = date
        });

        var hoursByMember = entries
            .GroupBy(e => e.TeamMemberId)
            .ToDictionary(g => g.Key, g => g.Sum(e => e.Time));

        var missingCount = 0;

        foreach (var member in members)
        {
            var expected = member.HoursPerWeek / WorkDaysPerWeek;
            var logged = hoursByMember.GetValueOrDefault(member.Id);

            if(logged < expected)
            {
                missingCount++;
                _logger.LogWarning(
                    "{MemberName} logged {LoggedHours}h on {Date}, expected {ExpectedHours}h (missing {MissingHours}h)",
                    member.Name, logged, date, expected, expected - logged); 
            }  
        }

        _logger.LogInformation(
            "Missing hours check for {Date}: {MissingCount} of {MemberCount} active members are under expected hours",
            date, missingCount, members.Count);
    }
    


    private static DateOnly GetPreviousWorkday(DateOnly today)
    {
        var day = today.AddDays(-1);

        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            day = day.AddDays(-1);

        return day;
    }
}