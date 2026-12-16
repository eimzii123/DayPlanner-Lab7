Console.WriteLine("Планировщик дня");

// Создание задачи
TaskItem task = TaskCreator.CreateTask(
    "Подготовить отчет", "high");

Console.WriteLine($"Название: {task.Title}");
Console.WriteLine($"Приоритет: {task.Priority}");
Console.WriteLine($"Выполнена: {task.IsCompleted}");

// Выполнение задачи
TaskManager.CompleteTask(task);

Console.WriteLine("Статус после выполнения:");
Console.WriteLine($"Выполнена: {task.IsCompleted}");