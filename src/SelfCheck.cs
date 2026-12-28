namespace IerOverlay
{
    using System;
    using System.Windows;
    using System.Windows.Media;
    using System.Windows.Media.Imaging;

    using Google.Protobuf;

    using Grpc.Net.Client;

    using IerOverlay.Game;
    using IerOverlay.Overlay;

    using Sc.Game.Telemetry.V1;

    // Used while packaging: "IER-Overlay.exe --check" proves that the packaged program has every part it needs.
    // It shows nothing, doesn't connect to the game, and works while the overlay is running.
    internal static class SelfCheck
    {
        // 0 when everything works.
        public static Int32 Run()
        {
            try
            {
                var sent = new TelemetryStreamResponse
                {
                    Game = new GameFrame { State = GameState.InGame },
                    Actor = new ActorFrame
                    {
                        State = new ActorState(),
                        Vitals = new ActorVitals { Health = new Gauge { Current = 1, Max = 1 } },
                    },
                };
                var frame = TelemetryStreamResponse.Parser.ParseFrom(sent.ToByteArray());
                using var channel = GrpcChannel.ForAddress("http://127.0.0.1:1");
                _ = new GameTelemetryService.GameTelemetryServiceClient(channel);

                var panel = new StatPanel();
                panel.Update(PanelContent.Read(frame), Whereabouts.Read(frame), false);
                var window = new OverlayWindow(panel);
                panel.Measure(new Size(Double.PositiveInfinity, Double.PositiveInfinity));
                panel.Arrange(new Rect(panel.DesiredSize));
                var picture = new RenderTargetBitmap((Int32)panel.ActualWidth, (Int32)panel.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                picture.Render(panel);
                var pixels = new Int32[picture.PixelWidth * picture.PixelHeight];
                picture.CopyPixels(pixels, picture.PixelWidth * 4, 0);
                window.Close();

                using var menu = new System.Windows.Forms.ContextMenuStrip();
                using var icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath);
                return icon != null && Array.Exists(pixels, p => p != 0) ? 0 : 2;
            }
            catch (Exception)
            {
                return 1;
            }
        }
    }
}
