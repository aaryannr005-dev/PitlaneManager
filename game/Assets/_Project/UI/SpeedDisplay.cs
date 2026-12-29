using PitlaneManager.Core;
using UnityEngine;
using UnityEngine.UI;

namespace PitlaneManager.UI
{
    /// <summary>
    /// Displays vehicle speed in km/h on a uGUI Text component.
    /// Throttles UI updates and skips redundant string assignments to avoid per-frame allocations.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SpeedDisplay : MonoBehaviour
    {
        private const float MetersPerSecondToKmh = 3.6f;

        [Header("UI Reference")]
        [SerializeField] private Text speedText;

        [Header("Speed Source")]
        [Tooltip("Optional MonoBehaviour implementing IKartTelemetry.")]
        [SerializeField] private MonoBehaviour telemetrySource;
        [Tooltip("Optional Rigidbody fallback used when telemetrySource is unassigned.")]
        [SerializeField] private Rigidbody fallbackRigidbody;

        [Header("Formatting & Throttling")]
        [SerializeField] private string unitSuffix = " km/h";
        [Tooltip("Minimum seconds between display updates (0.08s ≈ 12.5 Hz).")]
        [SerializeField, Min(0f)] private float updateInterval = 0.08f;
        [Tooltip("Only rebuilds text when the rounded integer speed changes.")]
        [SerializeField] private bool updateOnlyOnIntegerChange = true;

        private IKartTelemetry _telemetry;
        private float _elapsedSinceUpdate;
        private int _lastDisplayedSpeed = int.MinValue;

        private void Awake()
        {
            if (speedText == null)
            {
                speedText = GetComponent<Text>();
            }

            CacheTelemetrySource();
        }

        private void OnValidate()
        {
            CacheTelemetrySource();
        }

        private void OnEnable()
        {
            _elapsedSinceUpdate = 0f;
            _lastDisplayedSpeed = int.MinValue;
            RefreshDisplay(force: true);
        }

        private void Update()
        {
            _elapsedSinceUpdate += Time.unscaledDeltaTime;
            if (_elapsedSinceUpdate < updateInterval)
            {
                return;
            }

            _elapsedSinceUpdate = 0f;
            RefreshDisplay(force: false);
        }

        /// <summary>
        /// Assigns telemetry and/or Rigidbody sources at runtime.
        /// </summary>
        public void SetSource(MonoBehaviour newTelemetrySource, Rigidbody newFallbackRigidbody = null)
        {
            telemetrySource = newTelemetrySource;
            fallbackRigidbody = newFallbackRigidbody;
            CacheTelemetrySource();
            RefreshDisplay(force: true);
        }

        private void RefreshDisplay(bool force)
        {
            if (speedText == null)
            {
                return;
            }

            int roundedKmh = Mathf.RoundToInt(Mathf.Max(0f, ReadSpeedKmh()));
            if (!force && updateOnlyOnIntegerChange && roundedKmh == _lastDisplayedSpeed)
            {
                return;
            }

            _lastDisplayedSpeed = roundedKmh;
            speedText.text = string.Concat(roundedKmh.ToString(), unitSuffix);
        }

        private float ReadSpeedKmh()
        {
            if (_telemetry != null)
            {
                return _telemetry.SpeedKmh;
            }

            if (fallbackRigidbody != null)
            {
                return fallbackRigidbody.linearVelocity.magnitude * MetersPerSecondToKmh;
            }

            return 0f;
        }

        private void CacheTelemetrySource()
        {
            _telemetry = telemetrySource as IKartTelemetry;
        }
    }
}
