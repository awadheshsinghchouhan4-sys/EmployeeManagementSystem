using project.Models;
using project.Services;
using Project.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Project
{

    public class Program
    {
        static void Main(string[] args)
        {
            SortingService sort = new SortingService();
            // Calling the AuthServices Class 
            if (!AuthService.LoginForm())
            {
                return;
            }

            bool point = true;
            // create service once so added employees persist across menu iterations
            EmployeeService empService = new EmployeeService();
            while (point)
            {
                Console.WriteLine("\n--------Main Menu ------");
                Console.WriteLine("1)Add Employee");
                Console.WriteLine("2)View Employee");
                Console.WriteLine("3) Sort Employee");
                Console.WriteLine("4)Find Nth Highest Salary");
                Console.WriteLine("5) Find Duplicate Names ");
                Console.WriteLine("6) Reverse Employee Names ");
                Console.WriteLine("7) Calculate Bonuses ");
                Console.WriteLine("8) Exit ");
                Console.Write("Enter the Choice :");
                int choice = Convert.ToInt32(Console.ReadLine().Trim());
                switch (choice)
                {
                    case 1:

                        empService.AddEmployee();

                        break;

                    case 2:
                        Console.WriteLine("-----------------------------------------------------------------------------------------------------------------------");
                        empService.ViewEmployees();
                        Console.WriteLine("----------------------------------------------------------------------------------------------------------------------------");
                        break;

                    case 3:
                        Console.WriteLine("Enter The Choice that what you want :");
                        Console.WriteLine("1) Bubble Sort ");
                        Console.WriteLine("2) Selection Sort ");
                        Console.WriteLine("3)  Quick Sort ");
                        int sortChoice = Convert.ToInt32(Console.ReadLine().Trim());

                        Console.WriteLine("-----------------------------------------------------------------------------------------------------------------------");
                        empService.DisplaySortingEmployee(sortChoice);
                        empService.ViewEmployees();
                        Console.WriteLine("----------------------------------------------------------------------------------------------------------------------------");
                        break;

                    case 4:
                        //Console.WriteLine("Find Nth Highest Salary  :");
                        Console.Write(" Enter the number that salary you want :");
                        int n = Convert.ToInt32(Console.ReadLine());
                        empService.GetNthSalaryFromEmployee(n);
                        break;

                    case 5:
                        bool checkDuplicate;
                        empService.FindDuplicatesNames(out checkDuplicate);
                        if (checkDuplicate == false)
                        {
                            Console.WriteLine(" No Duplicate Names ");
                        }
                        break;

                    case 6:
                        empService.ReverseNames();
                        break;

                    case 7:
                        empService.DisplayBonus();
                        break;

                    case 8:
                        point = false;
                        break;

                    default:
                        Console.WriteLine(" Invalid input passes ");
                        point = false;
                        break;
                }
            }

        }
    }

}
    

