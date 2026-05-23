using TaskHub;

const string FileName = "tasks.json";

var manager = new TaskManager();

try
{
    manager.Load(await FileService.LoadAsync(FileName));
}
catch (Exception ex)
{
    Console.WriteLine($"Не удалось загрузить файл: {ex.Message}");
}

using var checker = new DeadlineChecker(manager);
checker.Start();

while (true)
{
    ShowMenu();
    var choice = ConsoleHelper.ReadText("Выбор: ");

    try
    {
        switch (choice)
        {
            case "1":
                CreateTask();
                break;
            case "2":
                ShowTasks(manager.Tasks);
                break;
            case "3":
                ShowTasks(manager.Filter(task => task.Status == HubTaskStatus.Done));
                break;
            case "4":
                ShowTasks(manager.Filter(task => task.Status != HubTaskStatus.Done));
                break;
            case "5":
                ShowTasks(manager.Filter(task => task.Priority == Priority.High));
                break;
            case "6":
                EditTask();
                break;
            case "7":
                DeleteTask();
                break;
            case "8":
                SearchTasks();
                break;
            case "9":
                ShowStats();
                break;
            case "10":
                await FileService.SaveAsync(FileName, manager.Tasks);
                Console.WriteLine("Задачи сохранены.");
                break;
            case "11":
                manager.Load(await FileService.LoadAsync(FileName));
                Console.WriteLine("Задачи загружены.");
                break;
            case "0":
                await FileService.SaveAsync(FileName, manager.Tasks);
                return;
            default:
                Console.WriteLine("Нет такого пункта.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}

void ShowMenu()
{
    Console.WriteLine("\n--- TaskHub ---");
    Console.WriteLine("1  - Создать задачу");
    Console.WriteLine("2  - Все задачи");
    Console.WriteLine("3  - Выполненные");
    Console.WriteLine("4  - Невыполненные");
    Console.WriteLine("5  - Высокий приоритет");
    Console.WriteLine("6  - Редактировать");
    Console.WriteLine("7  - Удалить");
    Console.WriteLine("8  - Поиск");
    Console.WriteLine("9  - Статистика");
    Console.WriteLine("10 - Сохранить");
    Console.WriteLine("11 - Загрузить");
    Console.WriteLine("0  - Выход");
}

void CreateTask()
{
    manager.Add(new HubTask
    {
        Title = ConsoleHelper.ReadText("Название: "),
        Description = ConsoleHelper.ReadText("Описание: "),
        Priority = ConsoleHelper.ReadEnum<Priority>("Приоритет:"),
        Deadline = ConsoleHelper.ReadDate("Дедлайн: "),
        Status = ConsoleHelper.ReadEnum<HubTaskStatus>("Статус:")
    });

    Console.WriteLine("Задача создана.");
}

void ShowTasks(List<HubTask> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Задач нет.");
        return;
    }

    foreach (var task in tasks)
        Console.WriteLine(task);
}

void EditTask()
{
    var task = manager.FindById(ConsoleHelper.ReadInt("Id задачи: "));

    if (task == null)
    {
        Console.WriteLine("Задача не найдена.");
        return;
    }

    var title = ConsoleHelper.ReadText($"Название ({task.Title}): ");
    var description = ConsoleHelper.ReadText($"Описание ({task.Description}): ");

    if (!string.IsNullOrWhiteSpace(title))
        task.Title = title;

    if (!string.IsNullOrWhiteSpace(description))
        task.Description = description;

    task.Priority = ConsoleHelper.ReadEnum<Priority>("Новый приоритет:");
    task.Status = ConsoleHelper.ReadEnum<HubTaskStatus>("Новый статус:");

    Console.WriteLine("Задача изменена.");
}

void DeleteTask()
{
    var id = ConsoleHelper.ReadInt("Id задачи: ");
    Console.WriteLine(manager.Delete(id) ? "Задача удалена." : "Задача не найдена.");
}

void SearchTasks()
{
    Console.WriteLine("1 - По названию");
    Console.WriteLine("2 - По статусу");
    Console.WriteLine("3 - По приоритету");

    switch (ConsoleHelper.ReadText("Выбор: "))
    {
        case "1":
            var text = ConsoleHelper.ReadText("Текст: ");
            ShowTasks(manager.Filter(task => task.Title.Contains(text, StringComparison.OrdinalIgnoreCase)));
            break;
        case "2":
            var status = ConsoleHelper.ReadEnum<HubTaskStatus>("Статус:");
            ShowTasks(manager.Filter(task => task.Status == status));
            break;
        case "3":
            var priority = ConsoleHelper.ReadEnum<Priority>("Приоритет:");
            ShowTasks(manager.Filter(task => task.Priority == priority));
            break;
    }
}

void ShowStats()
{
    Console.WriteLine($"Всего задач: {manager.Tasks.Count}");
    Console.WriteLine($"Выполнено: {manager.Tasks.Count(task => task.Status == HubTaskStatus.Done)}");
    Console.WriteLine($"Просрочено: {manager.Tasks.Count(task => task.IsOverdue)}");

    foreach (var item in manager.GetPriorityStats())
        Console.WriteLine($"{item.Key}: {item.Value}");
}
