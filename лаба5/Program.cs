using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.Serialization.Formatters.Binary;

delegate void DInput();
delegate void DOutput();

namespace лаба5
{
    class Program
    {
        const string filename = "C:\\Users\\snachi\\Desktop\\rrrr.dat";
        static void Main(string[] args)
        {
            Employee obj1 = new Employee("Antonov", "q", "w", 4, 1);
            Employee obj2 = new Employee("Govov", "e", "r", 5, 3);
            Employee obj3 = new Employee("Belov", "t", "y", 6, 7);

            //Сформировали коллекцию элементов
            SortedSet<Employee> Employers1 = new SortedSet<Employee>();
            Employers1.Add(obj1);
            Employers1.Add(obj2);
            Employers1.Add(obj3);
            //Вывели содержимое коллекции на экран
            ShowColl(Employers1);

            //Сохранили содержимое всей коллекции в файл.
            SaveCollection(Employers1, filename);

            //Удалили содержимое коллекции
            Employers1.Clear();
            obj1 = new Employee();
            obj2 = new Employee();
            obj3 = new Employee();

            //Создали новую коллекцию и зачитали содержимое коллекции из сохраненного файла
            SortedSet<Employee> Employers2 = Recovery(filename);

            //Вывели содержимое коллекции на экран
            Console.WriteLine("Новая коллекция:\n");
            ShowColl(Employers2);
        }
        static void ShowColl(SortedSet<Employee> Employe)
        {
            foreach (Employee obj in Employe) {
                obj.Output();
                Console.WriteLine();
            }
        }
        static void SaveCollection(SortedSet<Employee> collection, string fileName)
        {
            using (FileStream fs = new FileStream(fileName, FileMode.Create))
            {
                // создаем объект BinaryFormatter
                BinaryFormatter formatter = new BinaryFormatter();
                // получаем поток, куда будем записывать сериализованный объект
                formatter.Serialize(fs, collection);
            }
            Console.WriteLine("Объект сериализован");
        }
        static SortedSet<Employee> Recovery(string fileName)
        {
            using (FileStream stream = new FileStream(fileName, FileMode.Open))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (SortedSet<Employee>)formatter.Deserialize(stream);
            }
        }
    }
}
