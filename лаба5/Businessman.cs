using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаба5
{
    [Serializable]
    class Businessman : Self_Employeed{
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
        public override void Output(){
            base.Output();
            Console.WriteLine($"Бизнес: {business}");
        }
        static public bool operator |(Businessman p1, int p2){
            if( p1.experience < p2) return true;
            return false;
        }

        static public bool operator |(Businessman p1, string p2)
        {
            if(p1.Full_name.Length < 2) return false;
            if(p2.Length < 2) return false;
            if (String.Compare(p1.Full_name.Substring(0, Math.Min(p1.Full_name.Length, 7)), p2.Substring(0, Math.Min(p2.Length, 7))) == -1) return true;
            return false;
        }
        static public bool operator |(Businessman p1, Businessman p2)
        {
            if (p1.experience < p2.experience) return true;
            return false;
        }

        static public Businessman operator -(Businessman p1, string p2)
        {
            if(p1.Full_name.Length <2) return p1;
            p1.Full_name = p1.Full_name.Substring(0, 2) + p2 + p1.Full_name.Substring(2);
            return p1;
        }
        static public Businessman operator -(Businessman p1, Businessman p2)
        {
            if (p1.Full_name.Length < 2) return p1;
            p1.Full_name = p1.Full_name.Substring(0, 2) + p2.Full_name + p1.Full_name.Substring(2);
            return p1;
        }
        static public string operator -(string p1, Businessman p2)
        {
            if (p1.Length < 2) return p1;
            p1 = p1.Substring(0, 2) + p2.Full_name + p1.Substring(2);
            return p1;
        }
        static public Businessman operator -(Businessman p1, int p2)
        {
            if (p1.Full_name.Length < 2) return p1;
            p1.Full_name = p1.Full_name.Substring(0, 2) + p2.ToString() + p1.Full_name.Substring(2);
            return p1;
        }
    }
}
