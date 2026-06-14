using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба5
{
	[Serializable]
	class Translator :  Employee{

		public string language;
		public Translator(string Full_name, string company, string job_title, int salary, int experience, string language) : base(Full_name, company, job_title, salary, experience){
			this.language = language;
		}
		public Translator() : base() { 
			this.language = new String("None");
		}

		public new void Input(){
			base.Input();
			Console.WriteLine("Язык");
			language = Console.ReadLine();
		}
		public override void Output() {
			base.Output();
			Console.WriteLine($"Язык: {language}");
		}
	}
}
