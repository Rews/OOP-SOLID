namespace OOP_SOLID;

public class PersonalTask(string title, string description, string priority) 
    : MyTask(title, description), INotify
{
    public string Priority { get; private set; } = priority;

    public override string GetTaskDetails()
    {
        return $"ID: {Id} Статус: {Completed}, {Title}: {Description}, Приоритет: {Priority}";
    }

    public string NotifyUser()
    {
        return $"Напоминаем: Задача {Title} имеет приоритет {Priority}";
    }
}