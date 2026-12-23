using EduHub.Application.Common;
using EduHub.Application.Registrations;
using EduHub.Domain.Abstractions;
using EduHub.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace EduHub.Tests.Registrations;

public class RegisterForEventTests
{
    private readonly Mock<IEventRepository> _events = new();
    private readonly Mock<IRegistrationRepository> _registrations = new();
    private readonly Mock<IUnitOfWork> _uow = new();

    private RegisterForEventCommandHandler CreateHandler()
        => new(_events.Object, _registrations.Object, _uow.Object,
            NullLogger<RegisterForEventCommandHandler>.Instance);

    private static Event CreateSampleEvent(int capacity = 10)
        => Event.Create("Workshop .NET", Guid.NewGuid(), DateTime.UtcNow.AddDays(5), capacity);

    [Fact]
    public async Task Register_Valid_AddsAndSavesOnce()
    {
        var ev = CreateSampleEvent(capacity: 5);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _registrations.Setup(x => x.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);
        _uow.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id));

        Assert.Equal(ev.Id, result.EventId);
        Assert.Equal(memberId, result.MemberId);
        _registrations.Verify(x => x.Add(It.Is<Registration>(r => r.MemberId == memberId && r.EventId == ev.Id)), Times.Once);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Register_UnknownEvent_ThrowsNotFound()
    {
        var eventId = Guid.NewGuid();
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(eventId, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, eventId)));

        _registrations.Verify(x => x.Add(It.IsAny<Registration>()), Times.Never);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_Duplicate_ThrowsConflict()
    {
        var ev = CreateSampleEvent(capacity: 5);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        _registrations.Verify(x => x.Add(It.IsAny<Registration>()), Times.Never);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Register_WhenFull_ThrowsBusinessRule()
    {
        var ev = CreateSampleEvent(capacity: 2);
        var memberId = Guid.NewGuid();

        _events.Setup(x => x.GetByIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ev);
        _registrations.Setup(x => x.MemberExistsAsync(memberId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _registrations.Setup(x => x.ExistsAsync(memberId, ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _registrations.Setup(x => x.CountActiveByEventIdAsync(ev.Id, It.IsAny<CancellationToken>())).ReturnsAsync(2);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            CreateHandler().HandleAsync(new RegisterForEventCommand(memberId, ev.Id)));

        _registrations.Verify(x => x.Add(It.IsAny<Registration>()), Times.Never);
        _uow.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
