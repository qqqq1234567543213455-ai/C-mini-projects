using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба1
{
    public class Businessman : Self_Employeed{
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
            Console.WriteLine("Бизнес");
            business = Console.ReadLine();
        }
        public new void Output(){
            base.Output();
            Console.WriteLine($"Бизнес: {business}");
        }
    }
}
