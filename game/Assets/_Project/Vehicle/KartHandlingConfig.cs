using UnityEngine;

namespace PitlaneManager.Vehicle
{
    /// <summary>
    /// Tunable handling parameters for the sprint-01 kart controller.
    /// </summary>
    [CreateAssetMenu(fileName = "KartHandlingConfig", menuName = "Pitlane Manager/Kart Handling Config")]
    public sealed class KartHandlingConfig : ScriptableObject
    {
        [Header("Speed & Longitudinal")]
        [Min(1f)] public float maxSpeedMs = 25f;
        [Min(1f)] public float maxReverseSpeedMs = 8f;
        [Min(0.1f)] public float acceleration = 18f;
        [Min(0.1f)] public float braking = 26f;
        [Min(0.1f)] public float reverseAcceleration = 12f;

        [Header("Steering")]
        [Min(1f)] public float maxTurnRateDegPerSec = 115f;
        [Min(0f)] public float minSteerSpeedMs = 0.5f;
        [Min(0.5f)] public float fullSteerSpeedMs = 8f;
        [Range(0.2f, 1f)] public float highSpeedSteerFactor = 0.65f;

        [Header("Grip & Stability")]
        [Min(0f)] public float lateralGrip = 10f;
        [Min(0f)] public float downforce = 4f;
        [Min(0f)] public float rollingDrag = 1.2f;
        [Min(0f)] public float airDrag = 0.15f;
        public Vector3 centreOfMassOffset = new Vector3(0f, -0.35f, 0.1f);

        [Header("Ground Check")]
        [Min(0.05f)] public float groundCheckDistance = 0.65f;
        [Min(0f)] public float groundCheckOriginOffset = 0.25f;
        public LayerMask groundLayerMask = ~0;
    }
}
