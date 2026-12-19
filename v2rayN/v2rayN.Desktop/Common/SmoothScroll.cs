using System.Diagnostics;

namespace v2rayN.Desktop.Common;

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
        scrollViewer.AddHandler(InputElement.PointerWheelChangedEvent, new SmoothScrollState(scrollViewer).OnPreviewMouseWheel, RoutingStrategies.Tunnel);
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
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(15)
            };
            _timer.Tick += OnTick;
        }

        private double MaxOffset => Math.Max(0, _scrollViewer.Extent.Height - _scrollViewer.Viewport.Height);

        public void OnPreviewMouseWheel(object? sender, PointerWheelEventArgs e)
        {
            var max = MaxOffset;
            if (max <= 0)
            {
                return;
            }

            // Handle the tunnelling event here so the inner ListBox/ScrollViewer cannot swallow it.
            e.Handled = true;

            if (!_running)
            {
                _target = _scrollViewer.Offset.Y;
            }

            var delta = e.Delta.Y;
            var step = Math.Abs(delta) >= 1.0
                ? delta * 92.0
                : delta * 92.0;
            _target = Math.Clamp(_target - step, 0, max);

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

            var max = MaxOffset;
            _target = Math.Clamp(_target, 0, max);
            var current = _scrollViewer.Offset.Y;
            var diff = _target - current;
            if (Math.Abs(diff) <= 0.35)
            {
                _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, _target);
                _running = false;
                _timer.Stop();
                return;
            }

            // Time-based exponential easing: settles in ~250 ms regardless of frame rate.
            var factor = Math.Clamp(1.0 - Math.Exp(-dt / 0.055), 0.05, 1.0);
            _scrollViewer.Offset = new Vector(_scrollViewer.Offset.X, current + diff * factor);
        }
    }
}
