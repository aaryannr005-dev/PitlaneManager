using PitlaneManager.Core;
using UnityEngine;

namespace PitlaneManager.Vehicle
{
    /// <summary>
    /// Drives purely visual kart animations (front wheel steering, wheel spin, steering wheel rotation)
    /// from an IKartTelemetry source with zero per-frame allocations and zero physics modifications.
    /// </summary>
    public sealed class KartVisualController : MonoBehaviour
    {
        [Header("Telemetry")]
        [SerializeField] private MonoBehaviour telemetrySource;

        [Header("Steering Pivots (Local Y)")]
        [SerializeField] private Transform frontLeftSteerPivot;
        [SerializeField] private Transform frontRightSteerPivot;
        [SerializeField] private float maxFrontWheelSteerDeg = 28f;
        [SerializeField] private float steerSmoothing = 14f;

        [Header("Wheel Spin (Local X)")]
        [SerializeField] private Transform frontLeftWheel;
        [SerializeField] private Transform frontRightWheel;
        [SerializeField] private Transform rearLeftWheel;
        [SerializeField] private Transform rearRightWheel;
        [SerializeField] private float wheelRadius = 0.15f;

        [Header("Steering Wheel")]
        [SerializeField] private Transform steeringWheelPivot;
        [SerializeField] private float maxSteeringWheelDeg = 110f;
        [SerializeField] private Vector3 steeringWheelLocalAxis = Vector3.forward;

        private IKartTelemetry telemetry;
        private float currentSteerNormalized;
        private float wheelSpinAngleDeg;

        private Quaternion flSteerBaseRot = Quaternion.identity;
        private Quaternion frSteerBaseRot = Quaternion.identity;
        private Quaternion flWheelBaseRot = Quaternion.identity;
        private Quaternion frWheelBaseRot = Quaternion.identity;
        private Quaternion rlWheelBaseRot = Quaternion.identity;
        private Quaternion rrWheelBaseRot = Quaternion.identity;
        private Quaternion steeringWheelBaseRot = Quaternion.identity;
        private Vector3 normalizedSteeringAxis = Vector3.forward;

        private void Awake()
        {
            ResolveTelemetry();
            CacheBaseRotations();
        }

        private void ResolveTelemetry()
        {
            if (telemetrySource is IKartTelemetry assigned)
            {
                telemetry = assigned;
                return;
            }

            telemetry = GetComponentInParent<IKartTelemetry>();
        }

        private void CacheBaseRotations()
        {
            if (frontLeftSteerPivot != null) flSteerBaseRot = frontLeftSteerPivot.localRotation;
            if (frontRightSteerPivot != null) frSteerBaseRot = frontRightSteerPivot.localRotation;
            if (frontLeftWheel != null) flWheelBaseRot = frontLeftWheel.localRotation;
            if (frontRightWheel != null) frWheelBaseRot = frontRightWheel.localRotation;
            if (rearLeftWheel != null) rlWheelBaseRot = rearLeftWheel.localRotation;
            if (rearRightWheel != null) rrWheelBaseRot = rearRightWheel.localRotation;
            if (steeringWheelPivot != null) steeringWheelBaseRot = steeringWheelPivot.localRotation;

            normalizedSteeringAxis = steeringWheelLocalAxis.sqrMagnitude > 0.0001f
                ? steeringWheelLocalAxis.normalized
                : Vector3.forward;
        }

        private void Update()
        {
            if (telemetry == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            float targetSteer = Mathf.Clamp(telemetry.Steer, -1f, 1f);
            float t = steerSmoothing > 0f ? 1f - Mathf.Exp(-steerSmoothing * dt) : 1f;
            currentSteerNormalized = Mathf.Lerp(currentSteerNormalized, targetSteer, t);

            float frontSteerAngle = currentSteerNormalized * maxFrontWheelSteerDeg;
            Quaternion steerRot = Quaternion.AngleAxis(frontSteerAngle, Vector3.up);

            if (frontLeftSteerPivot != null)
            {
                frontLeftSteerPivot.localRotation = flSteerBaseRot * steerRot;
            }

            if (frontRightSteerPivot != null)
            {
                frontRightSteerPivot.localRotation = frSteerBaseRot * steerRot;
            }

            float safeRadius = Mathf.Max(wheelRadius, 0.01f);
            wheelSpinAngleDeg = Mathf.Repeat(
                wheelSpinAngleDeg + (telemetry.SpeedMs / safeRadius) * Mathf.Rad2Deg * dt,
                360f);
            Quaternion spinRot = Quaternion.AngleAxis(wheelSpinAngleDeg, Vector3.right);

            if (frontLeftWheel != null)
            {
                frontLeftWheel.localRotation = flWheelBaseRot * spinRot;
            }

            if (frontRightWheel != null)
            {
                frontRightWheel.localRotation = frWheelBaseRot * spinRot;
            }

            if (rearLeftWheel != null)
            {
                rearLeftWheel.localRotation = rlWheelBaseRot * spinRot;
            }

            if (rearRightWheel != null)
            {
                rearRightWheel.localRotation = rrWheelBaseRot * spinRot;
            }

            if (steeringWheelPivot != null)
            {
                float swAngle = -currentSteerNormalized * maxSteeringWheelDeg;
                steeringWheelPivot.localRotation =
                    steeringWheelBaseRot * Quaternion.AngleAxis(swAngle, normalizedSteeringAxis);
            }
        }
    }
}
