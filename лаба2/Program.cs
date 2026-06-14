using System;


namespace лаба2
{
    class Program
    {
        static void Main(string[] args)
        {
            Businessman obj1 = new Businessman();
            Self_Employeed obj2 = new Self_Employeed("Antonov", "Rosbank", "security", 24000, 3, 234);
            Employee obj3 = new Employee();
            obj1.Output();
            Console.WriteLine("");
            obj2.Output();
            Console.WriteLine("");
            obj2.Input();
            obj3.Output();
        }
    }
}
