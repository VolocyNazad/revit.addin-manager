using System.IO;
using AddinManager.Core.Storage;

namespace AddinManager.Launcher.Services;

/// <summary>Coalesces rapid settings changes and flushes the latest snapshot atomically.</summary>
internal sealed class DebouncedSettingsWriter : IDisposable
{
    private static readonly TimeSpan DefaultDelay = TimeSpan.FromMilliseconds(300);

    private readonly TimeSpan _delay;
    private readonly Lock _gate = new();
    private readonly Timer _timer;
    private string? _pendingPath;
    private string? _pendingText;
    private bool _disposed;

    internal DebouncedSettingsWriter(TimeSpan? delay = null)
    {
        _delay = delay ?? DefaultDelay;
        _timer = new Timer(OnTimerElapsed, null, Timeout.Infinite, Timeout.Infinite);
    }

    internal void Schedule(string path, string text)
    {
        lock (_gate)
        {
            if (_disposed) return;
            _pendingPath = path;
            _pendingText = text;
            _timer.Change(_delay, Timeout.InfiniteTimeSpan);
        }
    }

    internal void Flush()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            WritePendingLocked();
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _timer.Change(Timeout.Infinite, Timeout.Infinite);
            WritePendingLocked();
            _disposed = true;
        }

        _timer.Dispose();
    }

    private void OnTimerElapsed(object? state)
    {
        lock (_gate)
        {
            if (_disposed) return;
            WritePendingLocked();
        }
    }

    private void WritePendingLocked()
    {
        if (_pendingPath is null || _pendingText is null) return;
        string path = _pendingPath;
        string text = _pendingText;
        _pendingPath = null;
        _pendingText = null;
        try
        {
            AtomicFile.WriteAllText(path, text);
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            // Settings are a convenience; the in-memory choice stays usable when the file cannot be written.
        }
    }
}
