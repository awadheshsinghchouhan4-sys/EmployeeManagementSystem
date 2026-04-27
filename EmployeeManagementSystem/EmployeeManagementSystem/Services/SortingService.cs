using project.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Services
{
    public class SortingService
    {
        

        // implementaion of the selection Sort 
        public void SelectionSort(List<Employee> employees)
        {
           
            int n = employees.Count;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (employees[j].salary < employees[minIndex].salary)
                    {
                        minIndex = j;
                    }
                }

                // Swap in temp list
                var temp = employees[i];
                employees[i] = employees[minIndex];
                employees[minIndex] = temp;
            }

            
        }



        // Bubble sort methods 

        public void BubbleSort(List<Employee> employees)
        {
            int n = employees.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (employees[j].salary > employees[j + 1].salary)
                    {
                        // swaping of element in the list 
                        var temp = employees[j];
                        employees[j] = employees[j + 1];
                        employees[j + 1] = temp;
                    }
                }
            }

            
        }


        // Calling the the Quick Sort 


        // Quick Sort 
        public void QuickSort(List<Employee> list, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(list, low, high);

                QuickSort(list, low, pivotIndex - 1);
                QuickSort(list, pivotIndex + 1, high);
            }
        }

        private int Partition(List<Employee> list, int low, int high)
        {
            double pivot = list[high].salary; // pivot
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (list[j].salary < pivot)
                {
                    i++;
                    Swap(list, i, j);
                }
            }

            Swap(list, i + 1, high);

            return i + 1;
        }

        private void Swap(List<Employee> list, int i, int j)
        {
            var temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }



    }
}
