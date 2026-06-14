using System;
using System.IO;
using System.Collections;

delegate void DInput();
delegate void DOutput();

namespace лаба5
{
    class Program
    {
        const string filename = "C:\\Users\\snachi\\Desktop\\rr.txt";
        static void Main(string[] args)
        {
            Employee obj1 = new Employee("q", "q", "q", 4, 0);
            Employee obj2 = new Employee("q", "q", "q", 5, 0);
            Employee obj3 = new Employee("q", "q", "q", 6, 0);

            ArrayList a1 = new ArrayList();
            a1.Add(obj1.Get_salary());
            a1.Add(obj2.Get_salary());
            a1.Add(obj3.Get_salary());
            a1.Add(obj1.Get_salary());
            for (int i = 0; i < a1.Count; i++)
                Console.WriteLine(a1[i]);
            Console.WriteLine();


            ArrayList a2 = new ArrayList();
            a2.Add(12);
            a2.Add(45);
            a2.Add(78);
            a2.Add(65);
            for (int i = 0; i < a2.Count; i++)
                Console.WriteLine(a2[i]);
            Console.WriteLine();


            ArrayList a3 = f(a1, a2);
            for (int i = 0; i < a3.Count; i++)
                Console.WriteLine(a3[i]);
            Console.WriteLine();
        }
        static ArrayList f(ArrayList a, ArrayList b)
        {
            static ArrayList ff(ArrayList a, ArrayList b, int t, int z)
            {
                if (t != z) {
                    a.Add(b[z]);
                    z++;
                    ff(a, b, t, z);
                }
                return a; 
            }
            ArrayList aa = new ArrayList();
            ff(aa, a, a.Count, 0);
            ff(aa, b, b.Count, 0);

            return aa;
        }
    }
}
