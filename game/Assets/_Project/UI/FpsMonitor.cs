using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace PitlaneManager.UI
{
    /// <summary>
    /// Lightweight rolling-average FPS monitor using uGUI Text.
    /// Uses a pre-allocated ring buffer and throttled UI updates to minimize mobile GC and Canvas rebuild overhead.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FpsMonitor : MonoBehaviour
    {
        [Header("UI Reference")]
        [SerializeField] private Text fpsText;

        [Header("Sampling & Throttling")]
        [Tooltip("Number of recent frames averaged for the rolling FPS readout.")]
        [SerializeField, Range(5, 120)] private int sampleWindowSize = 30;
        [Tooltip("Seconds between UI text refreshes.")]
        [SerializeField, Min(0.05f)] private float updateInterval = 0.5f;
        [SerializeField] private bool showFrameTimeMs = true;

        private readonly StringBuilder _stringBuilder = new StringBuilder(24);
        private float[] _frameTimeSamples;
        private int _sampleIndex;
        private int _validSamples;
        private float _sampleSum;
        private float _elapsedSinceUpdate;

        private int _lastDisplayedFps = int.MinValue;
        private int _lastDisplayedTenthsMs = int.MinValue;

        private void Awake()
        {
            if (fpsText == null)
            {
                fpsText = GetComponent<Text>();
            }

            AllocateBuffer();
        }

        private void OnEnable()
        {
            ResetCounters();
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt > 0f)
            {
                RecordSample(dt);
            }

            _elapsedSinceUpdate += dt;
            if (_elapsedSinceUpdate < updateInterval || _validSamples == 0)
            {
                return;
            }

            _elapsedSinceUpdate = 0f;
            RefreshDisplay();
        }

        private void AllocateBuffer()
        {
            int clampedSize = Mathf.Clamp(sampleWindowSize, 5, 120);
            _frameTimeSamples = new float[clampedSize];
        }

        private void ResetCounters()
        {
            if (_frameTimeSamples == null || _frameTimeSamples.Length != sampleWindowSize)
            {
                AllocateBuffer();
            }
            else
            {
                System.Array.Clear(_frameTimeSamples, 0, _frameTimeSamples.Length);
            }

            _sampleIndex = 0;
            _validSamples = 0;
            _sampleSum = 0f;
            _elapsedSinceUpdate = 0f;
            _lastDisplayedFps = int.MinValue;
            _lastDisplayedTenthsMs = int.MinValue;
        }

        private void RecordSample(float dt)
        {
            _sampleSum -= _frameTimeSamples[_sampleIndex];
            _frameTimeSamples[_sampleIndex] = dt;
            _sampleSum += dt;

            _sampleIndex = (_sampleIndex + 1) % _frameTimeSamples.Length;
            if (_validSamples < _frameTimeSamples.Length)
            {
                _validSamples++;
            }
        }

        private void RefreshDisplay()
        {
            if (fpsText == null || _sampleSum <= 0f)
            {
                return;
            }

            float avgDelta = _sampleSum / _validSamples;
            int fps = Mathf.RoundToInt(1f / avgDelta);
            float frameTimeMs = avgDelta * 1000f;
            int tenthsMs = Mathf.RoundToInt(frameTimeMs * 10f);

            if (fps == _lastDisplayedFps && (!showFrameTimeMs || tenthsMs == _lastDisplayedTenthsMs))
            {
                return;
            }

            _lastDisplayedFps = fps;
            _lastDisplayedTenthsMs = tenthsMs;

            _stringBuilder.Clear();
            _stringBuilder.Append(fps).Append(" FPS");

            if (showFrameTimeMs)
            {
                int wholeMs = tenthsMs / 10;
                int fracMs = Mathf.Abs(tenthsMs % 10);
                _stringBuilder.Append(" (").Append(wholeMs).Append('.').Append(fracMs).Append(" ms)");
            }

            fpsText.text = _stringBuilder.ToString();
        }
    }
}
