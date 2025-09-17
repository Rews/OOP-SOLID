namespace OOP_SOLID;

public class MyTask(string title, string description)
{
    private static int _nextId = 0;
    public int Id { get; } = _nextId++;
    public string Title { get; private set; } = title;
    public string Description { get; private set; } = description;
    public bool Completed { get; } = false;

    public void Update(string title, string description)
    {
        Title =  title;
        Description = description;
    }

    public virtual string GetTaskDetails()
    {
        return $"ID: {Id} Статус: {Completed}, {Title}: {Description}";
    }
}