namespace OOP_SOLID;

public class MyTaskManager
{
    private readonly List<MyTask> _tasks = new();

    public void AddMyTask(MyTask task)
    {
        _tasks.Add(task);
    }

    public void RemoveTask(int taskId)
    {
        var index = _tasks.FindIndex(task => task.Id == taskId);
        if (index >= 0)
            _tasks.RemoveAt(index);
    }

    public bool UpdateTask(int taskId, string title, string description)
    {
       var task = _tasks.Find(task => task.Id == taskId);
       task?.Update(title, description);
       return task != null;
    }

    public List<MyTask> GetMyTasks()
    {
        return _tasks.ToList();
    }

    public List<MyTask> GetTasksByStatus(bool completed)
    {
        return _tasks.FindAll(task => task.Completed == completed);
    }

    public void NotifyUser()
    {
        _tasks.ForEach(x=>Console.WriteLine((x as INotify)?.NotifyUser()));
    }
}