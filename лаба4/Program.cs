using System;

delegate void DInput();
delegate void DOutput();

namespace лаба4
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee obj1 = new Employee("Antonov", "q", "q", 0, 1);
            Employee obj2 = new Employee("Belov", "q", "q", 0, 3);
            Employee obj3 = new Employee("G", "q", "q", 0, 3);
            Employee obj4 = new Employee("Semenov", "q", "q", 0, 5);
            DInput d1 = new DInput(obj1.Input);
            d1();
            Console.WriteLine("");
            DOutput d = new DOutput(obj1.Output); ;
            d();
            Console.WriteLine("");
            d = obj2.Output;
            d += obj3.Output;
            d += obj4.Output;
            d();
            Console.WriteLine("");
            d -= obj4.Output;
            d -= obj2.Output;
            d();
        }
    }
}
