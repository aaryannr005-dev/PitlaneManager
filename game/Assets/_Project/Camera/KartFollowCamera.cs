using PitlaneManager.Core;
using UnityEngine;

namespace PitlaneManager.Camera
{
    /// <summary>
    /// Lightweight third-person follow camera for kart gameplay.
    /// Reads target transform and optional telemetry without modifying vehicle physics.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class KartFollowCamera : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform target;
        [Tooltip("Optional MonoBehaviour implementing IKartTelemetry for FOV speed kick.")]
        [SerializeField] private MonoBehaviour telemetrySource;
        [Tooltip("Optional Rigidbody fallback used for speed-based FOV kick when telemetrySource is unassigned.")]
        [SerializeField] private Rigidbody targetRigidbody;

        [Header("Framing")]
        [SerializeField] private Vector3 followOffset = new Vector3(0f, 3.2f, -6.5f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.0f, 4.0f);
        [Tooltip("Stabilizes camera horizon against kerb pitch/roll while preserving yaw tracking.")]
        [SerializeField] private bool stabilizeRollAndPitch = true;

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float positionDamping = 10f;
        [SerializeField, Min(0f)] private float rotationDamping = 12f;
        [SerializeField] private bool snapOnStart = true;

        [Header("Speed FOV Kick (Optional)")]
        [SerializeField] private bool enableSpeedFovKick = true;
        [SerializeField, Range(30f, 110f)] private float baseFieldOfView = 60f;
        [SerializeField, Min(0f)] private float maxFovBoost = 12f;
        [SerializeField, Min(1f)] private float maxSpeedKmhForFov = 120f;
        [SerializeField, Min(0f)] private float fovDamping = 6f;

        private UnityEngine.Camera _camera;
        private IKartTelemetry _telemetry;

        public Transform Target => target;

        private void Awake()
        {
            _camera = GetComponent<UnityEngine.Camera>();
            CacheTelemetrySource();
        }

        private void OnValidate()
        {
            CacheTelemetrySource();
        }

        private void Start()
        {
            if (snapOnStart && target != null)
            {
                SnapToTarget();
            }
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            float dt = Time.deltaTime;
            Quaternion basis = GetTargetBasis();

            Vector3 desiredPosition = target.position + basis * followOffset;
            float posAlpha = ComputeDampingFactor(positionDamping, dt);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, posAlpha);

            Vector3 lookAtPoint = target.position + basis * lookAtOffset;
            Vector3 lookDirection = lookAtPoint - transform.position;
            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
                float rotAlpha = ComputeDampingFactor(rotationDamping, dt);
                transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotAlpha);
            }

            UpdateFov(dt);
        }

        /// <summary>
        /// Assigns a new follow target and optional telemetry/rigidbody references at runtime.
        /// </summary>
        public void SetTarget(Transform newTarget, MonoBehaviour newTelemetrySource = null, Rigidbody newTargetRigidbody = null, bool snapImmediately = false)
        {
            target = newTarget;
            telemetrySource = newTelemetrySource;
            targetRigidbody = newTargetRigidbody;
            CacheTelemetrySource();

            if (snapImmediately && target != null)
            {
                SnapToTarget();
            }
        }

        /// <summary>
        /// Immediately aligns camera position, rotation, and base FOV to the current target.
        /// </summary>
        public void SnapToTarget()
        {
            if (target == null)
            {
                return;
            }

            Quaternion basis = GetTargetBasis();
            transform.position = target.position + basis * followOffset;

            Vector3 lookAtPoint = target.position + basis * lookAtOffset;
            Vector3 lookDirection = lookAtPoint - transform.position;
            if (lookDirection.sqrMagnitude > 0.0001f)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            }

            if (enableSpeedFovKick && _camera != null)
            {
                _camera.fieldOfView = baseFieldOfView;
            }
        }

        private Quaternion GetTargetBasis()
        {
            if (!stabilizeRollAndPitch)
            {
                return target.rotation;
            }

            Vector3 flatForward = Vector3.ProjectOnPlane(target.forward, Vector3.up);
            if (flatForward.sqrMagnitude > 0.0001f)
            {
                return Quaternion.LookRotation(flatForward.normalized, Vector3.up);
            }

            return Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        }

        private void UpdateFov(float dt)
        {
            if (!enableSpeedFovKick || _camera == null)
            {
                return;
            }

            float speedKmh = ReadSpeedKmh();
            float speedRatio = Mathf.Clamp01(speedKmh / maxSpeedKmhForFov);
            float targetFov = baseFieldOfView + (maxFovBoost * speedRatio);
            float fovAlpha = ComputeDampingFactor(fovDamping, dt);

            _camera.fieldOfView = Mathf.Lerp(_camera.fieldOfView, targetFov, fovAlpha);
        }

        private float ReadSpeedKmh()
        {
            if (_telemetry != null)
            {
                return Mathf.Max(0f, _telemetry.SpeedKmh);
            }

            if (targetRigidbody != null)
            {
                return targetRigidbody.linearVelocity.magnitude * 3.6f;
            }

            return 0f;
        }

        private void CacheTelemetrySource()
        {
            _telemetry = telemetrySource as IKartTelemetry;
        }

        private static float ComputeDampingFactor(float damping, float dt)
        {
            if (damping <= 0f)
            {
                return 1f;
            }

            return 1f - Mathf.Exp(-damping * dt);
        }
    }
}
