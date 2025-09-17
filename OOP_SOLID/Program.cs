// See https://aka.ms/new-console-template for more information

using OOP_SOLID;
using OOP_SOLID.SOLID;
using OOP_SOLID.SOLID.I;
using OOP_SOLID.SOLID.L;

class Program
{
    static void Main(string[] args)
    {
        var myTaskManager = new MyTaskManager();
        myTaskManager.AddMyTask(new PersonalTask("Моя первая задача","Тут описание первой задачи","Низкий"));
        myTaskManager.AddMyTask(new PersonalTask("Моя вторая задача","Тут описание второй задачи","Средний"));
        myTaskManager.AddMyTask(new PersonalTask("Персональная задача", "Описание персональной задачи","Высокий"));
        myTaskManager.AddMyTask(new WorkTask("Рабочая задача", "Описание рабочей задачи", DateTime.Now));
        
        foreach (var task in myTaskManager.GetMyTasks())
        {
            Console.WriteLine(task.GetTaskDetails());
        }

        //var calculator = new DiscountCalculator();
        // var discount = calculator.CalculateDiscount("Silver", 100);
        // Console.WriteLine(discount);

        // var calculator1 = new DiscountCalculator(new RegularCustomerDiscount());
        // var calculator2 = new DiscountCalculator(new GoldCustomerDiscount());
        // var calculator3 = new DiscountCalculator(new SilverCustomerDiscount());
        //
        // Console.WriteLine($"Regular Discount: {calculator1.CalculateDiscount(100)}");
        // Console.WriteLine($"Gold Discount: {calculator2.CalculateDiscount(100)}");
        // Console.WriteLine($"Silver Discount: {calculator3.CalculateDiscount(100)}");

        
        // var list = new List<Bird>();
        // list.Add(new Bird());
        // list.Add(new Sparrow());
        // list.Add(new Penguin());
        //
        // foreach (var bird in list)
        // {
        //     if(bird is FlyingBird)
        //         (bird as FlyingBird)?.Fly();
        //     else
        //         bird.Move();
        // }
        
        // var workers = new List<IWorker>();
        // workers.Add(new HumanWorker());
        // workers.Add(new RobotWorker());
        //
        // foreach (var worker in workers)
        // {
        //     if(worker is IEatable)
        //         (worker as IEatable).Eat();
        //     (worker as IWorkable)?.Work();
        // }
    }
}