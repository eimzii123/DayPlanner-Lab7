public static class TaskManager
{
    public static void CompleteTask(TaskItem task)
    {
        task.IsCompleted = true;
    }
}