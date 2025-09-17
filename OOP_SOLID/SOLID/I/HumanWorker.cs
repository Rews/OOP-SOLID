namespace OOP_SOLID.SOLID.I;

public class HumanWorker: IEatable,  IWorkable, IWorker
{
    public void Work()
    {
        Console.WriteLine("Human Work");
    }

    public void Eat()
    {
        Console.WriteLine("Human Eat");
    }
}