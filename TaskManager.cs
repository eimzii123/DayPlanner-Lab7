public static class TaskManager
{
    // Отметка задачи как выполненной
    public static bool CompleteTask(TaskItem? task)
    {
        // Проверка существования и статуса задачи
        if (task == null || task.IsCompleted)
        {
            return false;
        }

        task.IsCompleted = true;
        return true;
    }
}