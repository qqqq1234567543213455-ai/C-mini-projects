using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба3
{
	class Employee : Abstruct1, Interface1
	{
		private int salary;
		public int experience;

		protected string job_title;

		public string company;
		public string Full_name;
		
		public Employee(string Full_name_, string company_, string job_title_, int salary_, int experience_)
		{
			this.Full_name = Full_name_;
			this.company = company_;
			this.job_title = job_title_;
			this.salary = salary_;
			this.experience = experience_;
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
			Console.WriteLine($"Должность: {salary}");
			Console.WriteLine($"Зарплата: {experience}");
			Console.WriteLine($"Опыт: {job_title}");
		}
	};
}
