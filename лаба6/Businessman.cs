using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;


namespace лаба6
{
    public class Businessman : Self_Employeed{

        [DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern void print_Businessman(ref Out_Businessman p);
        [DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
        private static extern Out_Businessman scanf_Businessman();

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct Out_Businessman
        {
            [MarshalAs(UnmanagedType.ByValTStr,SizeConst = 100)]

            public string business;
        }

        public string business;
    
        public Businessman(string Full_name, string company, string job_title, int salary, int experience, int duration_work, string business) : base(Full_name, company, job_title, salary, experience, duration_work)
        {
            this.business = business;
        }
        public Businessman() : base()
        {
            this.business = new String("None");
        }
        public new void Input(){
            base.Input();
            print("бизнес");
            Out_Businessman v = scanf_Businessman();
            business = v.business;
        }
        public new void Output(){
            base.Output();
            Out_Businessman v = new Out_Businessman();
            v.business = business;
            print_Businessman(ref v);
        }
    }
}
