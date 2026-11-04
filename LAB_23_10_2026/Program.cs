using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_23_10_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so hang");
            int m = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Nhap so cot"); 
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] A = new int[m, n];

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("NHAP A[" + i.ToString() + "," + j.ToString() + "] = ");
                    A[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(A[i, j].ToString() + " ");
                }
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
