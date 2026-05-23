public static class Stats {

    public static void Print(Repository<TaskItem> repo) {
        int total = repo.Count;
        int done = 0;
        int overdue = 0;
        int low = 0, med = 0, high = 0;

        DateTime now = DateTime.Now;
        foreach (TaskItem t in repo.GetAll()) {
            if (t.Status == Status.Done) done++;
            if (t.Status != Status.Done && t.Deadline < now) overdue++;

            if (t.Priority == Priority.Low) low++;
            else if (t.Priority == Priority.Medium) med++;
            else high++;
        }

        Console.WriteLine("=== Статистика ===");
        Console.WriteLine("Всего задач: " + total);
        Console.WriteLine("Выполнено: " + done);
        Console.WriteLine("Просрочено: " + overdue);
        Console.WriteLine("По приоритету:");
        Console.WriteLine("  низкий:  " + low);
        Console.WriteLine("  средний: " + med);
        Console.WriteLine("  высокий: " + high);
    }
}
