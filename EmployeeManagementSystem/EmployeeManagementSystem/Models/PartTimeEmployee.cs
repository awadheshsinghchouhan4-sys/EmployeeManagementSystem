using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Models
{
    public class PartTimeEmployee : Employee
    {
        public override double CalculateBonus()
        {
            return salary * 0.05;
        }
    }
}
