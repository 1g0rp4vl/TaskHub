namespace TaskHub;

public class DeadlineChecker : IDisposable
{
    private readonly TaskManager manager;
    private readonly CancellationTokenSource cts = new();

    public DeadlineChecker(TaskManager manager)
    {
        this.manager = manager;
    }

    public void Start()
    {
        Task.Run(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                var overdue = manager.Tasks.Where(task => task.IsOverdue).ToList();

                if (overdue.Count > 0)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"\nУведомление: просроченных задач: {overdue.Count}");
                    Console.ResetColor();
                }

                await Task.Delay(5000, cts.Token).ContinueWith(_ => { });
            }
        });
    }

    public void Dispose()
    {
        cts.Cancel();
        cts.Dispose();
    }
}
