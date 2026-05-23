// фоновая проверка дедлайнов
public class DeadlineWatcher : IDisposable {
    private Repository<TaskItem> repo;
    private int delayMs;
    private CancellationTokenSource cts;
    private Task? bgTask;
    private List<int> notified = new List<int>();

    public DeadlineWatcher(Repository<TaskItem> r, int seconds) {
        repo = r;
        delayMs = seconds * 1000;
        cts = new CancellationTokenSource();
    }

    public void Start() {
        bgTask = Task.Run(() => Run());
    }

    private async Task Run() {
        while (!cts.IsCancellationRequested) {
            try {
                await Task.Delay(delayMs, cts.Token);
            } catch {
                return;
            }

            DateTime now = DateTime.Now;
            foreach (TaskItem t in repo.GetAll()) {
                if (t.Status != Status.Done && t.Deadline < now) {
                    if (!notified.Contains(t.Id)) {
                        Console.WriteLine();
                        Console.WriteLine("!!! Просрочена задача #" + t.Id + " - " + t.Title +
                            " (дедлайн был " + t.Deadline.ToString("dd.MM.yyyy HH:mm") + ")");
                        notified.Add(t.Id);
                    }
                }
            }
        }
    }

    public void Dispose() {
        cts.Cancel();
        if (bgTask != null) {
            try { bgTask.Wait(); } catch { }
        }
    }
}
