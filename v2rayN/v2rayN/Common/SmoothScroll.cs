using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace v2rayN.Common;

/// <summary>
/// Adds smooth mouse-wheel scrolling to a ScrollViewer and makes sure wheel events
/// are handled even when the pointer is over child controls such as ListBox items.
/// </summary>
internal static class SmoothScroll
{
    private const string EnabledTag = "SmoothScrollEnabled";

    public static void Enable(ScrollViewer? scrollViewer)
    {
        if (scrollViewer == null || Equals(scrollViewer.Tag, EnabledTag))
        {
            return;
        }
        scrollViewer.Tag = EnabledTag;
        scrollViewer.PreviewMouseWheel += new SmoothScrollState(scrollViewer).OnPreviewMouseWheel;
    }

    private sealed class SmoothScrollState
    {
        private readonly ScrollViewer _scrollViewer;
        private readonly DispatcherTimer _timer;
        private double _target;
        private long _lastTick;
        private bool _running;

        public SmoothScrollState(ScrollViewer scrollViewer)
        {
            _scrollViewer = scrollViewer;
            _timer = new DispatcherTimer(DispatcherPriority.Input)
            {
                Interval = TimeSpan.FromMilliseconds(15)
            };
            _timer.Tick += OnTick;
        }

        public void OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (_scrollViewer.ScrollableHeight <= 0)
            {
                return;
            }

            // Handle the tunnelling event here so the inner ListBox/ScrollViewer cannot swallow it.
            e.Handled = true;

            if (!_running)
            {
                _target = _scrollViewer.VerticalOffset;
            }

            var delta = e.Delta;
            var step = Math.Abs(delta) >= 120
                ? (delta / 120.0) * 92.0
                : delta * 0.8;
            _target = Math.Clamp(_target - step, 0, _scrollViewer.ScrollableHeight);

            if (!_running)
            {
                _running = true;
                _lastTick = Stopwatch.GetTimestamp();
                _timer.Start();
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            var now = Stopwatch.GetTimestamp();
            var dt = Math.Clamp((now - _lastTick) / (double)Stopwatch.Frequency, 0.001, 0.05);
            _lastTick = now;

            _target = Math.Clamp(_target, 0, _scrollViewer.ScrollableHeight);
            var current = _scrollViewer.VerticalOffset;
            var diff = _target - current;
            if (Math.Abs(diff) <= 0.35)
            {
                _scrollViewer.ScrollToVerticalOffset(_target);
                _running = false;
                _timer.Stop();
                return;
            }

            // Time-based exponential easing: settles in ~250 ms regardless of frame rate.
            var factor = Math.Clamp(1.0 - Math.Exp(-dt / 0.055), 0.05, 1.0);
            _scrollViewer.ScrollToVerticalOffset(current + diff * factor);
        }
    }
}
