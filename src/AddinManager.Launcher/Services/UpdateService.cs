using AddinManager.Launcher.Abstractions.Services;
using Microsoft.Extensions.Logging;

namespace AddinManager.Launcher.Services;

/// <summary>Guards update checks against overlap and applies a timeout and cancellation.</summary>
/// <param name="checker">The checker that queries the release source.</param>
/// <param name="logger">The logger for unexpected check failures.</param>
public sealed class UpdateService(IUpdateChecker checker, ILogger<UpdateService> logger) : IUpdateService
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(15);
    private readonly Lock _gate = new();
    private bool _inProgress;

    /// <inheritdoc />
    public async Task<UpdateOutcome> CheckAsync(bool manualCheck, CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            if (_inProgress)
                return new UpdateOutcome(UpdateOutcomeKind.Busy);
            _inProgress = true;
        }

        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(Timeout);
            UpdateCheckResult result = await checker
                .CheckAsync(timeout.Token)
                .WaitAsync(timeout.Token)
                .ConfigureAwait(false);
            return UpdateResultEvaluator.Evaluate(result, manualCheck);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException exception)
        {
            logger.LogWarning(exception, "Update check timed out");
            return new UpdateOutcome(
                manualCheck ? UpdateOutcomeKind.Error : UpdateOutcomeKind.Ignore,
                Error: exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Update check failed");
            return new UpdateOutcome(
                manualCheck ? UpdateOutcomeKind.Error : UpdateOutcomeKind.Ignore,
                Error: exception.Message);
        }
        finally
        {
            lock (_gate)
            {
                _inProgress = false;
            }
        }
    }
}
