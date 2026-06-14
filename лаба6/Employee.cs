using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;

namespace лаба6
{
	public class Employee
	{

		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
		public static extern void print(string q);
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
		public static extern int scan_int();
		[DllImport("D:/Рабочий стол/сданы/5 семестр/з Techpr/лабы повис 2 семак/лаба6/x64/Debug/Dll1.dll", CharSet = CharSet.Unicode, CallingConvention = CallingConvention.Cdecl)]
		public static extern void scan_str(StringBuilder e);


		private int salary, experience;

		protected string job_title;

		public string company;
		public string Full_name;
		
		public Employee(string Full_name_, string company_, string job_title_, int salary_, int experience_)
		{
			this.Full_name = Full_name_;
			this.company = company_;
			this.job_title = job_title_;
			this.experience = experience_;
			this.salary = salary_;
		}
		public Employee()
		{
			this.Full_name = new String("None");
			this.company = new String("None");
			this.job_title = new String("None");
			this.experience = 0;
			this.salary = 0;
		}

		public void Input()
		{
			StringBuilder e = new StringBuilder();
			print("Введите Фамилию");
			scan_str(e);
			Full_name = e.ToString();

			print("Компанию");
			scan_str(e);
			company = e.ToString();

			print("Должность");
			scan_str(e);
			job_title = e.ToString();

			print("Зарплату");
			salary = scan_int();

			print("Опыт");
			experience = scan_int();
		}
		public void Output()
		{
			print($"Фамилия: {Full_name}");
			print($"Компания: {company}");
			print($"Должность: {job_title}");
			print($"Зарплата: {salary}");
			print($"Опыт: {experience}");
		}
	};
}
