using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace лаба6
{
    public class Translator :  Employee{
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		private static extern void print_Translator(ref Out_Translator p);
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		private static extern Out_Translator scanf_Translator();

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct Out_Translator
		{
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 100)]
			public string language;
		}
		public string language;
		public Translator(string Full_name, string company, string job_title, int salary, int experience, string language) : base(Full_name, company, job_title, salary, experience){
			this.language = language;
		}
		public Translator() : base() { 
			this.language = new String("None");
		}

		public new void Input(){
			base.Input();
			print("Язык");
			Out_Translator v = scanf_Translator();
			language = v.language;
		}
		public new void Output() {
			base.Output();
			Out_Translator v = new Out_Translator();
			v.language = language;
			print_Translator(ref v);
		}
	}
}
