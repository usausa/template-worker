namespace Template.Worker.Actions;

public sealed class HelloAction : IAction
{
    private readonly ILogger<HelloAction> log;

    private readonly TimeProvider timeProvider;

    public string Name => "hello";

    public HelloAction(ILogger<HelloAction> log, TimeProvider timeProvider)
    {
        this.log = log;
        this.timeProvider = timeProvider;
    }

    public ValueTask<ActionResult> ExecuteAsync(string[] args, CancellationToken cancellationToken)
    {
        if (log.IsEnabled(LogLevel.Information))
        {
            log.InfoHello(timeProvider.GetLocalNow(), String.Join(' ', args));
        }

        return ValueTask.FromResult(ActionResult.None);
    }
}
