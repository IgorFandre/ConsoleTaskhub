public enum Priority {
    Low,
    Medium,
    High
}

public enum Status {
    New,
    InProgress,
    Done
}

public class TaskItem : IEntity {
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public DateTime Deadline { get; set; }
    public Status Status { get; set; }

    public override string ToString() {
        // вывожу читаемо
        string p;
        if (Priority == Priority.Low) p = "низкий";
        else if (Priority == Priority.Medium) p = "средний";
        else p = "высокий";

        string st;
        if (Status == Status.New) st = "новая";
        else if (Status == Status.InProgress) st = "в работе";
        else st = "выполнена";

        string s = "#" + Id + " [" + st + "] " + Title +
            " (приоритет: " + p + ", дедлайн: " + Deadline.ToString("dd.MM.yyyy HH:mm") + ")";

        if (Description != "") {
            s = s + "\n    " + Description;
        }
        return s;
    }
}
