using IerOverlay.Game;
using IerOverlay.Overlay;

using Sc.Game.Telemetry.V1;

using Xunit;

public class ShipColorTests
{
    private static readonly Dictionary<string, string> None = new();

    private static ShipMaker Read(string className, string manufacturer = "") =>
        ShipMaker.Read(new TelemetryStreamResponse { Vehicle = new VehicleFrame { State = new VehicleState { ClassName = className, Manufacturer = manufacturer } } });

    [Fact]
    public void Reads_the_maker_from_the_class_name()
    {
        Assert.Equal(new ShipMaker("DRAK", "Drake Interplanetary"), Read("DRAK_Cutlass_Black", "Drake Interplanetary"));
        Assert.Equal(new ShipMaker("RSI", "RSI"), Read("rsi_aurora_mr"));
        Assert.Null(Read(""));
        Assert.Null(Read("Cutlass"));
        Assert.Null(Read("_x"));
        Assert.Null(Read("Not a code_x"));
        Assert.Null(ShipMaker.Read(null));
        Assert.Null(ShipMaker.Read(new TelemetryStreamResponse()));
    }

    [Fact]
    public void Prefers_the_users_colour()
    {
        Assert.Equal(MakerColors.Standard, MakerColors.For(null, None));
        Assert.Equal(MakerColors.Standard, MakerColors.For("ZZZZ", None));
        Assert.NotEqual(MakerColors.Standard, MakerColors.For("DRAK", None));

        var color = MakerColors.For("DRAK", new Dictionary<string, string> { ["DRAK"] = MakerColors.Format(1, 0xAB, 255) });
        Assert.Equal((1, 0xAB, 255), (color.R, color.G, color.B));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("#12345")]
    [InlineData("#GGGGGG")]
    [InlineData("red")]
    public void Ignores_a_broken_colour(string text) =>
        Assert.Equal(MakerColors.For("DRAK", None), MakerColors.For("DRAK", new Dictionary<string, string> { ["DRAK"] = text }));
}
