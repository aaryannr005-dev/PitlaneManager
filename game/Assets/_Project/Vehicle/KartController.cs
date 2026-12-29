using PitlaneManager.Core;
using PitlaneManager.Input;
using UnityEngine;

namespace PitlaneManager.Vehicle
{
    /// <summary>
    /// Lightweight Rigidbody-based kart controller using Unity 6 linearVelocity API.
    /// Designed for predictable, mobile-friendly physics with zero per-step allocations.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class KartController : MonoBehaviour, IKartTelemetry
    {
        private const float MsToKmh = 3.6f;
        private const float ReverseDeadZoneMs = 0.2f;

        [SerializeField] private KartHandlingConfig config;
        [SerializeField] private MonoBehaviour inputProviderBehaviour;

        private Rigidbody rb;
        private IKartInputProvider inputProvider;

        public float SpeedMs { get; private set; }
        public float SpeedKmh => SpeedMs * MsToKmh;
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steer { get; private set; }
        public bool IsGrounded { get; private set; }

        // Default fallback values when KartHandlingConfig is not assigned.
        private float MaxSpeedMs => config != null ? config.maxSpeedMs : 25f;
        private float MaxReverseSpeedMs => config != null ? config.maxReverseSpeedMs : 8f;
        private float Acceleration => config != null ? config.acceleration : 18f;
        private float Braking => config != null ? config.braking : 26f;
        private float ReverseAcceleration => config != null ? config.reverseAcceleration : 12f;
        private float MaxTurnRateDegPerSec => config != null ? config.maxTurnRateDegPerSec : 115f;
        private float MinSteerSpeedMs => config != null ? config.minSteerSpeedMs : 0.5f;
        private float FullSteerSpeedMs => config != null ? config.fullSteerSpeedMs : 8f;
        private float HighSpeedSteerFactor => config != null ? config.highSpeedSteerFactor : 0.65f;
        private float LateralGrip => config != null ? config.lateralGrip : 10f;
        private float Downforce => config != null ? config.downforce : 4f;
        private float RollingDrag => config != null ? config.rollingDrag : 1.2f;
        private float AirDrag => config != null ? config.airDrag : 0.15f;
        private Vector3 CentreOfMassOffset => config != null ? config.centreOfMassOffset : new Vector3(0f, -0.35f, 0.1f);
        private float GroundCheckDistance => config != null ? config.groundCheckDistance : 0.65f;
        private float GroundCheckOriginOffset => config != null ? config.groundCheckOriginOffset : 0.25f;
        private LayerMask GroundLayerMask => config != null ? config.groundLayerMask : ~0;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass += CentreOfMassOffset;
            // Prevent pitch/roll tipping from fighting our arcade-sim traction model on flat tracks.
            rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            // Remove PhysX sliding friction so KartController's own drag & lateral grip govern motion cleanly.
            if (TryGetComponent(out Collider col) && col.sharedMaterial == null)
            {
                col.sharedMaterial = new PhysicsMaterial("KartChassis_Frictionless")
                {
                    dynamicFriction = 0f,
                    staticFriction = 0f,
                    bounciness = 0f,
                    frictionCombine = PhysicsMaterialCombine.Minimum,
                    bounceCombine = PhysicsMaterialCombine.Minimum
                };
            }

            if (inputProviderBehaviour is IKartInputProvider assigned)
            {
                inputProvider = assigned;
            }
            else if (TryGetComponent(out IKartInputProvider localProvider))
            {
                inputProvider = localProvider;
            }
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;

            ReadInput();
            CheckGrounded();

            Vector3 velocity = rb.linearVelocity;
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            float forwardSpeed = Vector3.Dot(velocity, forward);
            float lateralSpeed = Vector3.Dot(velocity, right);
            SpeedMs = Mathf.Abs(forwardSpeed);

            if (IsGrounded)
            {
                ApplyLongitudinalForces(forward, forwardSpeed, dt);
                ApplySteering(forwardSpeed, dt);
                ApplyLateralGrip(right, lateralSpeed, dt);
                ApplyDownforce();
            }
            else if (AirDrag > 0f)
            {
                rb.AddForce(-velocity * AirDrag, ForceMode.Acceleration);
            }
        }

        private void ReadInput()
        {
            if (inputProvider == null)
            {
                Throttle = 0f;
                Brake = 0f;
                Steer = 0f;
                return;
            }

            Throttle = Mathf.Clamp01(inputProvider.Throttle);
            Brake = Mathf.Clamp01(inputProvider.Brake);
            Steer = Mathf.Clamp(inputProvider.Steer, -1f, 1f);
        }

        private void CheckGrounded()
        {
            Vector3 origin = transform.position + transform.up * GroundCheckOriginOffset;
            IsGrounded = Physics.Raycast(
                origin,
                -transform.up,
                GroundCheckDistance + GroundCheckOriginOffset,
                GroundLayerMask,
                QueryTriggerInteraction.Ignore);
        }

        private void ApplyLongitudinalForces(Vector3 forward, float forwardSpeed, float dt)
        {
            float accel = 0f;

            if (Throttle > 0.01f)
            {
                if (forwardSpeed < MaxSpeedMs)
                {
                    accel += Throttle * Acceleration;
                }
            }

            if (Brake > 0.01f)
            {
                if (forwardSpeed > ReverseDeadZoneMs)
                {
                    float maxBrakeAccel = forwardSpeed / dt;
                    accel -= Mathf.Min(Brake * Braking, maxBrakeAccel);
                }
                else if (Throttle <= 0.01f && forwardSpeed > -MaxReverseSpeedMs)
                {
                    float remainingReverseSpeed = MaxReverseSpeedMs + forwardSpeed;
                    float maxReverseAccel = remainingReverseSpeed / dt;
                    accel -= Mathf.Min(Brake * ReverseAcceleration, maxReverseAccel);
                }
            }

            // Rolling drag gently slows the kart when coasting or exceeding max speed.
            if (Throttle <= 0.01f && Brake <= 0.01f)
            {
                float dragDelta = RollingDrag * dt;
                if (Mathf.Abs(forwardSpeed) <= dragDelta)
                {
                    rb.AddForce(-forward * (forwardSpeed / dt), ForceMode.Acceleration);
                }
                else
                {
                    accel -= Mathf.Sign(forwardSpeed) * RollingDrag;
                }
            }
            else if (AirDrag > 0f)
            {
                accel -= forwardSpeed * AirDrag;
            }

            if (Mathf.Abs(accel) > 0.0001f)
            {
                rb.AddForce(forward * accel, ForceMode.Acceleration);
            }
        }

        private void ApplySteering(float forwardSpeed, float dt)
        {
            float absSpeed = Mathf.Abs(forwardSpeed);
            if (absSpeed < MinSteerSpeedMs || Mathf.Abs(Steer) < 0.01f)
            {
                return;
            }

            float lowSpeedFactor = Mathf.InverseLerp(MinSteerSpeedMs, FullSteerSpeedMs, absSpeed);
            float highSpeedBlend = Mathf.InverseLerp(FullSteerSpeedMs, MaxSpeedMs, absSpeed);
            float speedFactor = lowSpeedFactor * Mathf.Lerp(1f, HighSpeedSteerFactor, highSpeedBlend);

            float directionSign = forwardSpeed >= 0f ? 1f : -1f;
            float yawDelta = Steer * directionSign * MaxTurnRateDegPerSec * speedFactor * dt;

            Quaternion turnRotation = Quaternion.Euler(0f, yawDelta, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }

        private void ApplyLateralGrip(Vector3 right, float lateralSpeed, float dt)
        {
            if (Mathf.Abs(lateralSpeed) < 0.001f)
            {
                return;
            }

            float damping = Mathf.Clamp01(LateralGrip * dt);
            float cancelAccel = (-lateralSpeed * damping) / dt;
            rb.AddForce(right * cancelAccel, ForceMode.Acceleration);
        }

        private void ApplyDownforce()
        {
            if (Downforce <= 0f)
            {
                return;
            }

            rb.AddForce(-transform.up * (Downforce * SpeedMs), ForceMode.Acceleration);
        }
    }
}
