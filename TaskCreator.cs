public static class TaskCreator
{
    public static TaskItem CreateTask(
        string title, string priority = "medium")
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new System.ArgumentException(
                "Название задачи не может быть пустым");
        }

        return new TaskItem
        {
            Title = title.Trim(),
            Priority = priority,
            IsCompleted = false
        };
    }
}