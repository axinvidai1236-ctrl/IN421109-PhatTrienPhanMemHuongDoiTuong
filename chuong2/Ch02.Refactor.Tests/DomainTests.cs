using EduHub.Ch02.Domain;

namespace Ch02.Refactor.Tests;

public class DomainTests
{
    private static Event NewEvent() =>
        new()
        {
            Id = Guid.NewGuid(),
            ClubId = Guid.NewGuid(),
            Title = "Workshop SOLID",
            Date = new DateTime(2026, 11, 20)
        };

    [Fact]
    public void Club_Create_WithValidName_ReturnsClub()
    {
        const string name = "Tech Club";

        var club = Club.Create(name, "Câu lạc bộ công nghệ");

        Assert.Equal(name, club.Name);
        Assert.NotEqual(Guid.Empty, club.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Club_Create_WithBlankName_ThrowsArgumentException(string name)
    {
        var act = () => Club.Create(name, "mô tả");

        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Club_Create_WithNameLongerThan100_ThrowsArgumentException()
    {
        var longName = new string('a', Club.MaxNameLength + 1);

        var act = () => Club.Create(longName, "mô tả");

        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void Club_HasRoom_DependsOnCurrentMemberCount(int memberCount, bool expected)
    {
        var club = Club.Create("Tech Club", "mô tả");

        var result = club.HasRoom(memberCount);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Event_Register_NewMember_ReturnsTrue()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();

        var added = ev.Register(memberId);

        Assert.True(added);
        Assert.Contains(memberId, ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_Register_SameMemberTwice_ReturnsFalse()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        var addedAgain = ev.Register(memberId);

        Assert.False(addedAgain);
        Assert.Single(ev.RegisteredMemberIds);
    }

    [Fact]
    public void Event_CheckIn_RegisteredMember_RecordsCheckIn()
    {
        var ev = NewEvent();
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        ev.CheckIn(memberId);

        Assert.Contains(memberId, ev.CheckedInMemberIds);
    }

    [Fact]
    public void Event_CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        var ev = NewEvent();

        var act = () => ev.CheckIn(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Event_AttendanceRate_WithNoRegistration_IsZero()
    {
        var ev = NewEvent();

        var rate = ev.AttendanceRate;

        Assert.Equal(0, rate);
    }

    [Fact]
    public void Event_AttendanceRate_OneOfTwoCheckedIn_IsHalf()
    {
        var ev = NewEvent();
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        ev.Register(a);
        ev.Register(b);
        ev.CheckIn(a);

        var rate = ev.AttendanceRate;

        Assert.Equal(0.5, rate);
    }
}
