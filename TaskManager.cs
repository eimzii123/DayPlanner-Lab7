public static class TaskManager
{
    public static bool CompleteTask(TaskItem? task)
    {
        if (task == null)
        {
            return false;
        }

        task.IsCompleted = true;
        return true;
    }
}