using project.Models;
using Project.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project.Services
{
    public class EmployeeService

    {
        // Creating of list of employee 
        List<Employee> employees = new List<Employee>();
        // initialization of object of another class 
        SortingService sortService = new SortingService();

        // 1 Add Employee to the list 
        public void AddEmployee()
        {
            Console.WriteLine("1.Full-Time \n 2.Part-Time");
            int typeChoice = int.Parse(Console.ReadLine().Trim());

            Employee emp;

            if (typeChoice == 1)
            {
                emp = new FullTimeEmployee();
                emp.type = "Full-Time";
            }
            else
            {
                emp = new PartTimeEmployee();
                emp.type = "Part-Time";
            }
             
            Console.Write("Id: ");
            emp.id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Name: ");
            emp.name = Console.ReadLine();

            Console.Write("Salary: ");
            emp.salary = Convert.ToDouble(Console.ReadLine());

            employees.Add(emp);
            Console.WriteLine(" Employee Added Successfully !!!!");

            
        }



        //  2 Displaying Employee Detailed 
        public void ViewEmployees()
        {
            Console.WriteLine("    ID     |       Name     |    Salary   |    Type   |    Bonus   |        Company Name             |" );
            Console.WriteLine();
            foreach (Employee e in employees)
            {
                e.DisplayDetails();
            }
        }





        // Using this method on the iterating employee details
        public void iterateEmployee(List<Employee> tempListEmp)
        {
            Console.WriteLine("++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
            foreach(Employee emp in tempListEmp)
            {
                emp.DisplayDetails();
            }
            Console.WriteLine("---------------------------------------------------------------------------");
           
        }

        // Calling the Quick Sort Outer method 
        public void QuickSortSelection(List<Employee>  employees)
        {
            int low = 0;
            int high = employees.Count;
            sortService.QuickSort(employees, low, high-1);
        }

        
        //  Sorting the Employee
        public void DisplaySortingEmployee(int sortChoice)
            {
         List<Employee> tempListEmp = new List<Employee>(employees);

            switch (sortChoice)
            {
                case 1:
                    sortService.BubbleSort(employees);
                    iterateEmployee(employees);
                    break;

                case 2:
                    sortService.SelectionSort(employees);
                    iterateEmployee(employees);
                    break;

                case 3:
                     QuickSortSelection(employees);
                     iterateEmployee(tempListEmp);
                    break;

                default:
                    Console.WriteLine("Invalid Choice ");
                    break;
            }
        }

        //    Duplicate Names
        public void FindDuplicatesNames(out bool checkDuplicate)
        {
            checkDuplicate = false;
            for (int i = 0; i < employees.Count; i++)
            {
                for (int j = i + 1; j < employees.Count; j++)
                {
                    if (employees[i].name.ToLower() == employees[j].name.ToLower())
                    {
                        Console.WriteLine("Duplicate: " + employees[i].name);
                        checkDuplicate=true;
                        break;
                    }

                }
            }
            
        }

        // get the nth maximum salary 

        public void GetNthSalaryFromEmployee(int n)
        {
            //sortService.BubbleSort(employees);
            QuickSortSelection(employees);
            int totalEmp = employees.Count;
            if (totalEmp>=n)
            {
            Console.WriteLine("\n name                          |             Salary ");

            Console.WriteLine($"{employees[totalEmp - n].name}  : {employees[totalEmp - n].salary}");
            }
            else
            {
                Console.WriteLine(" Employee not present ");
            }

        }


        // Reverse the Employees name 
        public void ReverseNames()
        {
            foreach (Employee emp in employees)
            {
                string[] nameList = emp.name.Split(' ');

                for (int i = nameList.Length - 1; i >= 0; i--)
                {
                    Console.Write(nameList[i] + " ");
                }

                Console.WriteLine();
            }
        }

        // Calculating bonus 

        public void DisplayBonus()
        {
            foreach(Employee e in employees)
            {
                Console.WriteLine($" Employee Type : {e.type} Bonus :{e.CalculateBonus()}");
            }
        }

        



    }
}
