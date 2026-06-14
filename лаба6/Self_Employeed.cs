using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace лаба6
{
	public class Self_Employeed : Employee{
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		private static extern void print_Self_Employeed(ref Out_Self_Employeed p);
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Unicode)]
		private static extern Out_Self_Employeed scanf_Self_Employeed();

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct Out_Self_Employeed
		{
			public int duration_work;
		}


		public int duration_work;

		public Self_Employeed(string Full_name, string company, string job_title, int salary, int experience, int duration_work) : base(Full_name,company, job_title, salary, experience){
			this.duration_work = duration_work;
		}
		public Self_Employeed() : base(){
			this.duration_work = 0;
		}
		public new void Input(){
			base.Input();
			Out_Self_Employeed v = scanf_Self_Employeed();
			print("Время работы");
			duration_work = v.duration_work;
		}
		public new void Output(){
			base.Output();
			Out_Self_Employeed v = new Out_Self_Employeed();
			v.duration_work = duration_work;
			print_Self_Employeed(ref v);
		}
	}
}
