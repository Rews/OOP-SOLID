namespace OOP_SOLID.SOLID.I;

public class RobotWorker: IWorkable, IWorker
{
    public void Work()
    {
        Console.WriteLine("Robot Work");
    }
}