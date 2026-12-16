public static class TaskCreator
{
    public static TaskItem CreateTask(
        string title, string priority = "medium")
    {
        return new TaskItem
        {
            Title = title,
            Priority = priority,
            IsCompleted = false
        };
    }
}