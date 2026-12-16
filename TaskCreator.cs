public static class TaskCreator
{
    public static TaskItem CreateTask(string title)
    {
        return new TaskItem
        {
            Title = title
        };
    }
}