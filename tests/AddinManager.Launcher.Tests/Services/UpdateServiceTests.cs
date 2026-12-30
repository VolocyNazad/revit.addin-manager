using AddinManager.Launcher.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace AddinManager.Launcher.Tests.Services;

public sealed class UpdateServiceTests
{
    [Fact]
    public async Task Overlapping_checks_return_busy_and_restore_after_completion()
    {
        var gate = new TaskCompletionSource<UpdateCheckResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var checker = new FakeUpdateChecker { Handler = _ => gate.Task };
        var service = new UpdateService(checker, NullLogger<UpdateService>.Instance);

        Task<UpdateOutcome> first = service.CheckAsync(manualCheck: true, TestContext.Current.CancellationToken);
        UpdateOutcome second = await service.CheckAsync(manualCheck: true, TestContext.Current.CancellationToken);

        Assert.Equal(UpdateOutcomeKind.Busy, second.Kind);
        gate.SetResult(new UpdateCheckResult(false, null, null, "1.0.0.0", null));
        UpdateOutcome firstOutcome = await first;

        Assert.Equal(UpdateOutcomeKind.UpToDate, firstOutcome.Kind);
        UpdateOutcome third = await service.CheckAsync(manualCheck: true, TestContext.Current.CancellationToken);
        Assert.Equal(UpdateOutcomeKind.UpToDate, third.Kind);
    }

    [Fact]
    public async Task Unexpected_failure_is_reported_as_error_for_manual_check()
    {
        var checker = new FakeUpdateChecker
        {
            Handler = _ => throw new InvalidOperationException("unexpected"),
        };
        var service = new UpdateService(checker, NullLogger<UpdateService>.Instance);

        UpdateOutcome outcome = await service.CheckAsync(manualCheck: true, TestContext.Current.CancellationToken);

        Assert.Equal(UpdateOutcomeKind.Error, outcome.Kind);
        Assert.Equal("unexpected", outcome.Error);
    }

    [Fact]
    public async Task Caller_cancellation_is_propagated_and_releases_the_guard()
    {
        var gate = new TaskCompletionSource<UpdateCheckResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        var checker = new FakeUpdateChecker { Handler = _ => gate.Task };
        var service = new UpdateService(checker, NullLogger<UpdateService>.Instance);
        using var cancellation = new CancellationTokenSource();
        Task<UpdateOutcome> running = service.CheckAsync(manualCheck: true, cancellation.Token);

        await cancellation.CancelAsync();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => running);

        gate.SetResult(new UpdateCheckResult(false, null, null, "1.0.0.0", null));
        UpdateOutcome next = await service.CheckAsync(manualCheck: true, TestContext.Current.CancellationToken);
        Assert.Equal(UpdateOutcomeKind.UpToDate, next.Kind);
    }
}
