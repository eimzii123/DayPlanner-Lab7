public static class TaskManager
{
    public static bool CompleteTask(TaskItem task)
    {
        task.IsCompleted = true;
        return true;
    }
}