// TaskHub - менеджер задач

Repository<TaskItem> repo = new Repository<TaskItem>();
string fileName = "tasks.json";
JsonStorage storage = new JsonStorage(fileName);
DeadlineWatcher watcher = new DeadlineWatcher(repo, 5);
watcher.Start();

Console.WriteLine("=== TaskHub - менеджер задач ===");
Console.WriteLine("Подсказка: введите 0 в любом запросе - возврат в меню.");
Console.WriteLine();

bool work = true;
while (work) {
    PrintMenu();
    Console.Write("Выбор: ");
    string? choice = Console.ReadLine();
    if (choice == null) break;

    try {
        if (choice == "1") CreateTask();
        else if (choice == "2") ShowList();
        else if (choice == "3") EditTask();
        else if (choice == "4") DeleteTask();
        else if (choice == "5") SearchTask();
        else if (choice == "6") Stats.Print(repo);
        else if (choice == "7") await SaveFile();
        else if (choice == "8") await LoadFile();
        else if (choice == "9") work = false;
        else Console.WriteLine("Неизвестная команда.");
    }
    catch (Cancel) {
        Console.WriteLine("Возврат в меню.");
    }
    catch (Exception ex) {
        Console.WriteLine("Ошибка: " + ex.Message);
    }

    Console.WriteLine();
}

watcher.Dispose();
storage.Dispose();
Console.WriteLine("До свидания!");


void PrintMenu() {
    Console.WriteLine("1. Создать задачу");
    Console.WriteLine("2. Список задач");
    Console.WriteLine("3. Редактировать задачу");
    Console.WriteLine("4. Удалить задачу");
    Console.WriteLine("5. Поиск");
    Console.WriteLine("6. Статистика");
    Console.WriteLine("7. Сохранить в файл");
    Console.WriteLine("8. Загрузить из файла");
    Console.WriteLine("9. Выход");
}

void CreateTask() {
    Console.Write("Название: ");
    string? title = Console.ReadLine();
    if (title == "0") throw new Cancel();
    if (title == null || title.Trim() == "") {
        Console.WriteLine("Название не может быть пустым.");
        return;
    }

    Console.Write("Описание: ");
    string? desc = Console.ReadLine();
    if (desc == "0") throw new Cancel();
    if (desc == null) desc = "";

    Priority prio = AskPriority();

    DateTime deadline;
    while (true) {
        Console.Write("Дедлайн (формат dd.MM.yyyy HH:mm): ");
        string? d = Console.ReadLine();
        if (d == "0") throw new Cancel();
        try {
            deadline = DateTime.Parse(d!);
            break;
        } catch {
            Console.WriteLine("Неверный формат, попробуйте снова.");
        }
    }

    TaskItem t = new TaskItem();
    t.Title = title;
    t.Description = desc;
    t.Priority = prio;
    t.Deadline = deadline;
    t.Status = Status.New;

    int id = repo.Add(t);
    Console.WriteLine("Задача создана. Id = " + id);
}

void ShowList() {
    Console.WriteLine("a. Все");
    Console.WriteLine("b. Выполненные");
    Console.WriteLine("c. Невыполненные");
    Console.WriteLine("d. Высокий приоритет");
    Console.Write("Выбор: ");
    string? c = Console.ReadLine();
    if (c == "0") throw new Cancel();

    List<TaskItem> list;
    if (c == "a") list = repo.GetAll();
    else if (c == "b") list = repo.Find(t => t.Status == Status.Done);
    else if (c == "c") list = repo.Find(t => t.Status != Status.Done);
    else if (c == "d") list = repo.Find(t => t.Priority == Priority.High);
    else {
        Console.WriteLine("Неизвестная команда.");
        return;
    }

    if (list.Count == 0) {
        Console.WriteLine("Задач нет.");
        return;
    }
    foreach (TaskItem t in list) {
        Console.WriteLine(t);
    }
}

void EditTask() {
    int id = AskInt("Id задачи: ");
    TaskItem? t = repo.GetById(id);
    if (t == null) {
        Console.WriteLine("Задача не найдена.");
        return;
    }

    Console.WriteLine("Текущая: " + t);
    Console.WriteLine("Что меняем? 1-название, 2-описание, 3-приоритет, 4-статус");
    Console.Write("Выбор: ");
    string? c = Console.ReadLine();
    if (c == "0") throw new Cancel();

    if (c == "1") {
        Console.Write("Новое название: ");
        string? nt = Console.ReadLine();
        if (nt == "0") throw new Cancel();
        if (nt != null && nt.Trim() != "") t.Title = nt;
    }
    else if (c == "2") {
        Console.Write("Новое описание: ");
        string? nd = Console.ReadLine();
        if (nd == "0") throw new Cancel();
        t.Description = nd ?? "";
    }
    else if (c == "3") {
        t.Priority = AskPriority();
    }
    else if (c == "4") {
        t.Status = AskStatus();
    }
    else {
        Console.WriteLine("Неизвестная команда.");
        return;
    }
    Console.WriteLine("Изменено.");
}

void DeleteTask() {
    int id = AskInt("Id задачи: ");
    if (repo.Remove(id)) Console.WriteLine("Удалено.");
    else Console.WriteLine("Задача не найдена.");
}

void SearchTask() {
    Console.WriteLine("a. По названию");
    Console.WriteLine("b. По статусу");
    Console.WriteLine("c. По приоритету");
    Console.Write("Выбор: ");
    string? c = Console.ReadLine();
    if (c == "0") throw new Cancel();

    List<TaskItem> list;
    if (c == "a") {
        Console.Write("Часть названия: ");
        string? q = Console.ReadLine();
        if (q == "0") throw new Cancel();
        string qq = (q ?? "").ToLower();
        list = repo.Find(t => t.Title.ToLower().Contains(qq));
    }
    else if (c == "b") {
        Status s = AskStatus();
        list = repo.Find(t => t.Status == s);
    }
    else if (c == "c") {
        Priority p = AskPriority();
        list = repo.Find(t => t.Priority == p);
    }
    else {
        Console.WriteLine("Неизвестная команда.");
        return;
    }

    if (list.Count == 0) {
        Console.WriteLine("Задач нет.");
        return;
    }
    foreach (TaskItem t in list) {
        Console.WriteLine(t);
    }
}

async Task SaveFile() {
    await storage.SaveAsync(repo.GetAll());
    Console.WriteLine("Сохранено в " + fileName);
}

async Task LoadFile() {
    List<TaskItem> loaded = await storage.LoadAsync();
    repo.Clear();
    foreach (TaskItem t in loaded) {
        repo.Add(t);
    }
    Console.WriteLine("Загружено задач: " + loaded.Count);
}

Priority AskPriority() {
    while (true) {
        Console.Write("Приоритет (1-низкий, 2-средний, 3-высокий): ");
        string? c = Console.ReadLine();
        if (c == "0") throw new Cancel();
        if (c == "1") return Priority.Low;
        if (c == "2") return Priority.Medium;
        if (c == "3") return Priority.High;
        Console.WriteLine("Не понял, повторите.");
    }
}

Status AskStatus() {
    while (true) {
        Console.Write("Статус (1-новая, 2-в работе, 3-выполнена): ");
        string? c = Console.ReadLine();
        if (c == "0") throw new Cancel();
        if (c == "1") return Status.New;
        if (c == "2") return Status.InProgress;
        if (c == "3") return Status.Done;
        Console.WriteLine("Не понял, повторите.");
    }
}

int AskInt(string prompt) {
    while (true) {
        Console.Write(prompt);
        string? s = Console.ReadLine();
        if (s == "0") throw new Cancel();
        int n;
        if (int.TryParse(s, out n)) return n;
        Console.WriteLine("Нужно число.");
    }
}

// класс для выхода из подменю
public class Cancel : Exception { }
