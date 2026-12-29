namespace PitlaneManager.Input
{
    /// <summary>
    /// Normalized driving input abstraction so keyboard, touch, or AI providers can be swapped cleanly.
    /// </summary>
    public interface IKartInputProvider
    {
        /// <summary>Throttle input in [0, 1].</summary>
        float Throttle { get; }

        /// <summary>Brake / reverse input in [0, 1].</summary>
        float Brake { get; }

        /// <summary>Steering input in [-1, 1], where negative is left and positive is right.</summary>
        float Steer { get; }
    }
}
