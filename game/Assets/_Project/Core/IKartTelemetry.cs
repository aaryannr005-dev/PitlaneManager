namespace PitlaneManager.Core
{
    /// <summary>
    /// Read-only telemetry contract exposed by a kart for camera, HUD, audio, and diagnostics.
    /// </summary>
    public interface IKartTelemetry
    {
        float SpeedKmh { get; }
        float SpeedMs { get; }
        float Throttle { get; }
        float Brake { get; }
        float Steer { get; }
        bool IsGrounded { get; }
    }
}
