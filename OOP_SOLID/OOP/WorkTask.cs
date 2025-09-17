namespace OOP_SOLID;

public class WorkTask(string title, string description, DateTime deadLine) 
    : MyTask(title, description), INotify
{
    public DateTime DeadLine { get; private set; } = deadLine;

    public override string GetTaskDetails()
    {
        return $"ID: {Id} Статус: {Completed}, {Title}: {Description}, DeadLine: {DeadLine}";
    }

    public string NotifyUser()
    {
        return $"Напоминаем: Задача {Title} имеет срок - {DeadLine}";
    }
}