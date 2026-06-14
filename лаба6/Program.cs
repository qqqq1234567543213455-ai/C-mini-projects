using System;
using System.Runtime.InteropServices;

namespace лаба6
{
    class Program
    {
        [DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
        public static extern void gett(ref qwe p);
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        
        public struct qwe
        {
            public struct tm
            {
                public int tm_sec; // секунды (0-59)
                public int tm_min; // минуты (0-59)
                public int tm_hour; // часы (0-23)
                int tm_mday; // день месяца (1-31)
                int tm_mon; // месяц (0-11)
                int tm_year; // год - 1900
                int tm_wday; // день недели (0-6, 0 - воскресенье)
                int tm_yday; // день года (0-365)
                int tm_isdst; // признак летнего времени
            };
            public int n;
            public tm data;
        }
        static void Main(string[] args)
        {
            /*Businessman obj1 = new Businessman("Antonov", "Rosbank", "security", 24000, 3, 234, "asdasd");
            Self_Employeed obj2 = new Self_Employeed("Antonov", "Rosbank", "security", 24000, 3, 234);
            Translator obj3 = new Translator();
            
            obj3.Input();
            obj3.Output();*/
            qwe v = new qwe();
            gett(ref v);
            Console.WriteLine($"{v.n} \n{v.data.tm_hour.ToString("D2")}:{v.data.tm_min.ToString("D2")}:{v.data.tm_sec.ToString("D2")}");
        }
    }
}
