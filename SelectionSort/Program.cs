using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SelectionSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of elements:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] arr = new int[n];
            Console.WriteLine("Enter the elements:");
            for(int i =0; i < n; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Orginal array:" + string.Join(",", arr));
            // Selection Sort Algorithm
            for (int i = 0; i < arr.Length - 1; i++)
            {
                int minindex = i;
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[j] < arr[minindex])
                    {
                        minindex = j;
                    }
                }
                // Swap
                int temp = arr[minindex];
                arr[minindex] = arr[i];
                arr[i] = temp;
            }
            Console.WriteLine("Sorted array:"+string.Join(",",arr));
        }
    }
}
