using System.Runtime.InteropServices;
using Microsoft.Extensions.Options;
using Microsoft.VisualBasic;
using Moq;
using Timesheet.Domain.Entities;
using TimeSheet.Application.Common.Exceptions;
using TimeSheet.Application.Requests.ProjectRequests;
using TimeSheet.Application.Project.Commands.UpdateProject;
using TimeSheet.Core.Repositories;
using TimeSheet.Core.Security;
using TimeSheet.Domain.Enums;
using TimeSheet.Application.Tests.Clients.Commands;

namespace TimeSheet.Application.Tests.Projects.Commands;



[TestFixture]
public class UpdateProjectHandlerTests
{
    private UpdateProjectTestContext context = null!;

    [SetUp]
    public void SetUp()
    {
        context = new UpdateProjectTestContext();
    }

    [Test]
    public void Handle_ProjectNotFound()
    {
        context.WithProject(exists: false);
             
        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.UpdateValidCommand(UpdateProjectTestContext.NewName), CancellationToken.None));

        context.VerifyProjectNotUpdated();
    }


    [Test]
    public void Handle_NewNameTakenByAnotherProject_ThrowsConflictException()
    {
        context
            .WithProject(exists: true)
            .WithName(UpdateProjectTestContext.NewName, exists: true)
            .WithClient(exists: true)
            .WithLead(exists: true);

        Assert.ThrowsAsync<ConflictException>(() =>
            context.Handler.Handle(context.UpdateValidCommand(UpdateProjectTestContext.NewName), CancellationToken.None));

        context.VerifyProjectNotUpdated();
    }

    [Test]
    public async Task Handle_SameNameDifferentCase_DoesNotCheckForDuplicate()
    {
        context
            .WithProject(exists: true)
            .WithClient(exists: true)
            .WithLead(exists: true);

        await context.Handler.Handle(context.UpdateValidCommand("VEGAIT"), CancellationToken.None);

        context.ProjectRepositoryMock.Verify(r => r.ExistsByNameAsync(It.IsAny<string>()), Times.Never);
        context.ProjectRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<ProjectModel>()), Times.Once);
    }

    [Test]
    public async Task Handle_ValidCommand()
    {
        context
               .WithProject(exists: true)
               .WithName(UpdateProjectTestContext.NewName, exists: false)
               .WithClient(exists: true)
               .WithLead(exists: true);

        await context.Handler.Handle(context.UpdateValidCommand(UpdateProjectTestContext.NewName), CancellationToken.None);

        context.ProjectRepositoryMock.Verify(r => r.UpdateAsync(It.Is<ProjectModel>(p =>
            p.Id == context.ProjectId &&
            p.Name == UpdateProjectTestContext.NewName &&
            p.Description == "Nova verzija" &&
            p.ProjectStatus == ProjectStatus.Archived &&
            p.ClientId == context.NewClinetId &&
            p.TeamMemberId == context.NewLeadId))


            , Times.Once);
    }

    [Test]

    public async Task Handle_ClientNotFound()
    {
        context
            .WithProject(exists: true)
            .WithName(UpdateProjectTestContext.NewName, exists: false)
            .WithClient(exists: false)
            .WithLead(exists: true);

        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.UpdateValidCommand(UpdateProjectTestContext.NewName), CancellationToken.None));

        context.VerifyProjectNotUpdated();
    }

    [Test]
    public async Task Handle_LeadNotFound()
    {
        context
            .WithProject(exists: true)
            .WithName(UpdateProjectTestContext.NewName, exists: false)
            .WithClient(exists: true)
            .WithLead(exists: false);

        Assert.ThrowsAsync<NotFoundException>(() =>
            context.Handler.Handle(context.UpdateValidCommand(UpdateProjectTestContext.NewName), CancellationToken.None));

        context.VerifyProjectNotUpdated();
    }

}
public class UpdateProjectTestContext
{
    public const string ExistingName = "VegaIT";
    public const string NewName = "Nina Media";
    public Guid ProjectId { get; } = Guid.NewGuid();
    public Guid NewClinetId { get; } = Guid.NewGuid();
    public Guid NewLeadId { get; } = Guid.NewGuid();

    public Mock<IProjectRepository> ProjectRepositoryMock { get; } = new();
    public Mock<IClientRepository> ClientRepositoryMock { get; } = new();
    public Mock<ITeamMemberRepository> TeamMemberRepositoryMock { get; } = new();
    public UpdateProjectHandler Handler { get; }

    public UpdateProjectTestContext()
    {
        Handler = new UpdateProjectHandler(ProjectRepositoryMock.Object,
        ClientRepositoryMock.Object, TeamMemberRepositoryMock.Object);
    }

    public UpdateProjectCommand UpdateValidCommand(string name)
    {
        return new UpdateProjectCommand(ProjectId, new UpdateProjectRequest
        {
            Name = name,
            Description = "Nova verzija",
            Status = ProjectStatus.Archived,
            ClientId = NewClinetId,
            LeadID = NewLeadId
        });
    }
    public UpdateProjectTestContext WithProject(bool exists)
    {
        var project = exists
            ? new ProjectModel(
                ProjectId, ExistingName, "stari opis", ProjectStatus.Active,
                Guid.NewGuid(), Guid.NewGuid())
            : null;
        
        ProjectRepositoryMock
            .Setup(r => r.GetByIdAsync(ProjectId, true))
            .ReturnsAsync(project);
        
        return this;
    }
    public UpdateProjectTestContext WithName(string name, bool exists)
    {
        ProjectRepositoryMock
            .Setup(r => r.ExistsByNameAsync(name))
            .ReturnsAsync(exists);

        return this;
    }

    public UpdateProjectTestContext WithClient(bool exists)
    {
        var client = exists
            ? new ClientModel(NewClinetId, NewName,
             "Bulevar", "Novi Sad", "21000", Country.Serbia)
            : null;

        ClientRepositoryMock
            .Setup(r => r.GetByIdAsync(NewClinetId))
            .ReturnsAsync(client);
       
        return this;
    }

    public UpdateProjectTestContext WithLead(bool exists)
    {
        var lead = exists
            ? new TeamMemberModel(NewLeadId, "Aleksa",
             "aleksa123", "aleksa.pele03@gmail.com",
             "hashed", 40, Role.Admin, MemberStatus.Active)
            : null;

        TeamMemberRepositoryMock
            .Setup(r => r.GetByIdAsync(NewLeadId))
            .ReturnsAsync(lead);
       
        return this;
    }
    public void VerifyProjectNotUpdated()
    {
        ProjectRepositoryMock.Verify(r => r.UpdateAsync(It.IsAny<ProjectModel>()), Times.Never);
    }

}