using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба5
{
	[Serializable]
	class Self_Employeed : Employee{
		public int duration_work;

		public Self_Employeed(string Full_name, string company, string job_title, int salary, int experience, int duration_work) : base(Full_name,company, job_title, salary, experience){
			this.duration_work = duration_work;
		}
		public Self_Employeed() : base(){
			this.duration_work = 0;
		}
		public new void Input(){
			base.Input();
			Console.WriteLine("Время работы");
			duration_work = Convert.ToInt32(Console.ReadLine());
		}
		public override void Output(){
			base.Output();
			Console.WriteLine($"Время работы: {duration_work}");
		}
	}
}
