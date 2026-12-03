using Moq;
using Timesheet.Domain.Entities;
using TimeSheet.Application.Common.Exceptions;
using TimeSheet.Application.TimeEntry.Queries.GetTimeEntryById;
using TimeSheet.Core.Repositories;
using TimeSheet.Core.Security;
using TimeSheet.Domain.Enums;

namespace TimeSheet.Application.Tests.TimeEntries.Queries;

[TestFixture]
public class GetTimeEntryHandlerTests
{
    private GetTimeEntryTestContext context = null!;

    [SetUp]
    public void SetUp()
    {
        context = new GetTimeEntryTestContext();
    }

    [Test]
    public void Handle_TimeEntryNotFound_ThrowsNotFoundException()
    {
        context.WithTimeEntry(exists: false);

        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.GetQuery(), CancellationToken.None));
    }

    [Test]
    public async Task Handle_TimeEntryFound()
    {
        context.WithTimeEntry(exists: true)
               .WithClient(exists: true)
               .WithCategory(exists: true)
               .WithProject(exists: true);

        var result = await context.Handler.Handle(context.GetQuery(), CancellationToken.None);

        Assert.That(result.Id, Is.EqualTo(context.timeEntryId));
        Assert.That(result.Hours, Is.EqualTo(GetTimeEntryTestContext.Hours));
        Assert.That(result.ProjectId, Is.EqualTo(context.projectId));
        Assert.That(result.ProjectName, Is.EqualTo(GetTimeEntryTestContext.ProjectName));
        Assert.That(result.ClientId, Is.EqualTo(context.clientId));
        Assert.That(result.ClientName, Is.EqualTo(GetTimeEntryTestContext.ClientName));
        Assert.That(result.CategoryId, Is.EqualTo(context.categoryId));
        Assert.That(result.CategoryName, Is.EqualTo(GetTimeEntryTestContext.CategoryName));
        Assert.That(result.TeamMemberId, Is.EqualTo(context.memberId));
    }

    [Test]
    public async Task Handle_MissingClient()
    {
        context.WithTimeEntry(exists: true)
               .WithProject(exists: true)
               .WithClient(exists: false)
               .WithCategory(exists: true);
        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.GetQuery(), CancellationToken.None));


    }

    [Test]
    public void Handle_NotOwner()
    {
        context.WithTimeEntry(exists: true)
               .WithDifferentUser();

        Assert.ThrowsAsync<ForbiddenException>(() =>
            context.Handler.Handle(context.GetQuery(), CancellationToken.None));
    }

    [Test]
    public async Task Handle_MissingProject()
    {
        context.WithTimeEntry(exists: true)
               .WithProject(exists: false)
               .WithClient(exists: true)
               .WithCategory(exists: true);
        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.GetQuery(), CancellationToken.None));
    }

    [Test]
    public async Task Handle_MissingCategory()
    {
        context.WithTimeEntry(exists: true)
               .WithProject(exists: true)
               .WithClient(exists: true)
               .WithCategory(exists: false);
        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.GetQuery(), CancellationToken.None));
    }
}

public class GetTimeEntryTestContext
{
    public const string ProjectName = "Project";
    public const string ClientName = "Aleksa";
    public const string CategoryName = "Backend Dev";
    public const double Hours = 7.5;
    public Guid timeEntryId { get; } = Guid.NewGuid();
    public Guid categoryId { get; } = Guid.NewGuid();
    public Guid projectId { get; } = Guid.NewGuid();
    public Guid clientId { get; } = Guid.NewGuid();
    public Guid memberId { get; } = Guid.NewGuid();

    public Mock<ITimeEntryRepository> TimeEntryRepositoryMock { get; } = new();
    public Mock<IClientRepository> ClientRepositoryMock { get; } = new();
    public Mock<ICategoryRepository> CategoryRepositoryMock { get; } = new();
    public Mock<IProjectRepository> ProjectRepositoryMock { get; } = new();
    public Mock<ICurrentUserService> CurrentUserServiceMock { get; } = new();
    public GetTimeEntryByIdHandler Handler { get; }

    public GetTimeEntryTestContext()
    {
        CurrentUserServiceMock.Setup(s => s.UserId).Returns(memberId);
        Handler = new GetTimeEntryByIdHandler(TimeEntryRepositoryMock.Object, ProjectRepositoryMock.Object, ClientRepositoryMock.Object, CategoryRepositoryMock.Object, CurrentUserServiceMock.Object);

    }

    public GetTimeEntryByIdQuery GetQuery()
    {
        return new GetTimeEntryByIdQuery(timeEntryId);
    }

    public GetTimeEntryTestContext WithTimeEntry(bool exists)
    {
        var timeEntry = exists
            ? new TimeEntryModel(timeEntryId, new DateOnly(2026, 11, 25),
                Hours, 0.5, "Opis",
                project: projectId,
                category: categoryId,
                teammember: memberId)
            : null;

        TimeEntryRepositoryMock
            .Setup(r => r.GetByIdAsync(timeEntryId))
            .ReturnsAsync(timeEntry);

        return this;
    }


    public GetTimeEntryTestContext WithClient(bool exists)
    {
        var client = exists
            ? new ClientModel(
                clientId, ClientName, "Bulevar 10", "Novi Sad", "21000", Country.Serbia
            )
            : null;

        ClientRepositoryMock
            .Setup(r => r.GetByIdAsync(clientId))
            .ReturnsAsync(client);

        return this;
    }


    public GetTimeEntryTestContext WithProject(bool exists)
    {
        var project = exists
            ? new ProjectModel(projectId, ProjectName, "Descripion", ProjectStatus.Active, clientId, memberId)
            : null;

        ProjectRepositoryMock
            .Setup(r => r.GetByIdAsync(projectId, true))
            .ReturnsAsync(project);
       
        return this;
    }
 
    public GetTimeEntryTestContext WithDifferentUser()
    {
        CurrentUserServiceMock
            .Setup(s => s.UserId)
            .Returns(Guid.NewGuid());
        return this;
    }

    public GetTimeEntryTestContext WithCategory(bool exists)
    { 
        var category = exists
            ? new CategoryModel(categoryId, CategoryName)
            : null;
        
        CategoryRepositoryMock
            .Setup(r => r.GetByIdAsync(categoryId))
            .ReturnsAsync(category);
        
        return this;
    }

}