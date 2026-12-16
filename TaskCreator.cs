public static class TaskCreator
{
    // Создание новой задачи
    public static TaskItem CreateTask(
        string title, string priority = "medium")
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new System.ArgumentException(
                "Название задачи не может быть пустым");
        }

        // Проверка допустимого приоритета
        if (priority != "low" &&
            priority != "medium" &&
            priority != "high")
        {
            throw new System.ArgumentException(
                "Недопустимый приоритет");
        }

        return new TaskItem
        {
            Title = title.Trim(),
            Priority = priority,
            IsCompleted = false
        };
    }
}