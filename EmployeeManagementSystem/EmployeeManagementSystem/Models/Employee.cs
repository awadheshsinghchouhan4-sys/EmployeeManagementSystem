using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Models
{
    public class Employee
    {
        public static string CompanyName = "Acuvate Corp";

        public int id { get; set; }
        public string name { get; set; }
        public double salary { get; set; }

        public string type { get; set; }

        public virtual double CalculateBonus()
        {
            return 0;
        }

        public virtual void DisplayDetails()
        {
            // display a single row (header is printed by the caller)
            
            Console.WriteLine($"{id}   |   {name}   |  {salary}   |   {type}   |   {CalculateBonus()}   |   {CompanyName} \n\n");

        }
    }
}
