using System;


namespace лаба3
{
    class Program
    {
        static void Main(string[] args)
        {
            Businessman obj1 = new Businessman("Antonov", "q", "q", 0, 1, 0, "q");
            Businessman obj2 = new Businessman("Belov", "q", "q", 0, 3, 0, "q");
            Businessman obj3 = new Businessman("G", "q", "q", 0, 3, 0, "q");
            Businessman obj4 = new Businessman("Semenov", "q", "q", 0, 5, 0, "q");
            string qwe = new string("asd");
            Console.WriteLine(obj1 | obj2);
            Console.WriteLine(obj2 | obj3);
            Console.WriteLine(obj3 | 2);
            Console.WriteLine(obj4 | 5);
            obj1 = obj1 - obj2;
            Console.WriteLine(obj1.Full_name);
            obj3 = obj3 - qwe;
            Console.WriteLine(obj3.Full_name);
            qwe = qwe - obj4;
            Console.WriteLine(qwe);
            obj4 = obj4 - 123;
            Console.WriteLine(obj4.Full_name);
        }
    }
}
