using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace лаба5
{
	class Employee : Abstruct1, Interface1, IComparable<Employee>
	{

		private int salary;
		public int experience;

		protected string job_title;

		public string company;
		public string Full_name;

		public int CompareTo(Employee? obj)
		{
			if (obj is null) throw new ArgumentException("Некорректное значение параметра");
			return Full_name.CompareTo(obj.Full_name);
		}

		public Employee(string Full_name, string company, string job_title, int salary, int experience)
		{
			this.Full_name = Full_name;
			this.company = company;
			this.job_title = job_title;
			this.salary = salary;
			this.experience = experience;
		}
		public Employee()
		{
			this.Full_name = new String("None");
			this.company = new String("None");
			this.job_title = new String("None");
			this.salary = 0;
			this.experience = 0;
		}

		public void Input()
		{

			string str;

			Console.WriteLine("Введите Фамилию");
			str = Console.ReadLine();
			Full_name = str;

			Console.WriteLine("Компанию");
			str = Console.ReadLine();
			company = str;

			Console.WriteLine("Должность");
			str = Console.ReadLine();
			job_title = str;

			Console.WriteLine("Зарплату");
			salary = Convert.ToInt32(Console.ReadLine());

			Console.WriteLine("Опыт");
			experience = Convert.ToInt32(Console.ReadLine());
		}
		public override void Output()
		{
			Console.WriteLine($"Фамилия: {Full_name}");
			Console.WriteLine($"Компания: {company}");
			Console.WriteLine($"Должность: {job_title}");
			Console.WriteLine($"Зарплата: {salary}");
			Console.WriteLine($"Опыт: {experience}");
		}
		public int Get_salary()
        {
			return salary;

		}
		public void Save(StreamWriter sw)
		{
			sw.WriteLine($"{Full_name}");
			sw.WriteLine($"{company}");
			sw.WriteLine($"{job_title}");
			sw.WriteLine($"{salary}");
			sw.WriteLine($"{experience}");
		}
		public bool Recovery(StreamReader sr)
		{
			string name = sr.ReadLine();
			if (name == null) return false;
			this.Full_name = name;
			this.company = sr.ReadLine();
			this.job_title = sr.ReadLine();
			this.salary = Convert.ToInt32(sr.ReadLine());
			this.experience = Convert.ToInt32(sr.ReadLine());
			return true;
		}
	}
}
