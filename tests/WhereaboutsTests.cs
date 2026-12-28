using IerOverlay.Game;

using Sc.Game.Telemetry.V1;

using Xunit;

public class WhereaboutsTests
{
    private static Whereabouts Read(ActorLocation location, uint crimeStat = 0) =>
        Whereabouts.Read(new TelemetryStreamResponse { Actor = new ActorFrame { State = new ActorState { Location = location, CrimeStat = crimeStat } } });

    private static LocationName Named(string name) => new() { DisplayName = name };

    [Fact]
    public void Names_the_two_innermost_places_and_the_law()
    {
        var location = new ActorLocation { Hierarchy = { Named("Stanton System"), Named("Hurston"), Named(" Lorville ") }, Jurisdiction = Named("Hurston Dynamics"), ArmisticeZone = true };
        Assert.Equal(new Whereabouts("Lorville, Hurston", "Hurston Dynamics", true, 2), Read(location, 2));
    }

    [Fact]
    public void Copes_with_missing_names()
    {
        Assert.Equal(new Whereabouts("Nyx System", null, false, 0), Read(new ActorLocation { Hierarchy = { Named("Nyx System"), Named("") } }));
        Assert.Equal(new Whereabouts(null, null, false, 0), Read(new ActorLocation { Jurisdiction = Named(" ") }));
        Assert.Equal(new Whereabouts(null, null, false, 1), Read(null, 1));
        Assert.Null(Whereabouts.Read(null));
        Assert.Null(Whereabouts.Read(new TelemetryStreamResponse()));
    }

    [Theory]
    [InlineData(0, Level.Normal)]
    [InlineData(1, Level.Low)]
    [InlineData(2, Level.Low)]
    [InlineData(3, Level.Critical)]
    [InlineData(5, Level.Critical)]
    public void Warns_about_the_crime_stat(uint crimeStat, Level expected) => Assert.Equal(expected, Read(null, crimeStat).CrimeLevel);
}
