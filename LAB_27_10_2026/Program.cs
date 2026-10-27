using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_27_10_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Bai 1: Tinh tong cac so tu 1 den n
            double T = 0;
            for( int i = 0 ; i < 4 ; i++)
            {
                T = 0;
                Console.WriteLine("i = " + i.ToString());
                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine("j = " + j.ToString());
                    T = T + i;
                    Console.WriteLine("T = " + T.ToString());
                }
            }
            Console.WriteLine("T = " + T.ToString());
            Console.ReadLine();





            // Bai 2:
            // Phần I: Nhập vào dãy n số (A), tách thành 2 dãy: dãy (B) > 0 và dãy (C) < 0

            //       (1)
            //        │
            //        ▼
            //┌───────────────┐
            //│  h = 0; k = 0 │
            //└───────┬───────┘
            //        │
            //        ▼
            //┌───────────────┐
            //│     i = 0     │
            //└───────┬───────┘
            //        │
            //        ▼ ◄──────────────────────────────────────────────┐
            //  /           \                                          │
            // / i < n       \   (-Sai)                                │
            // \             / ─────────────► (2)(Kết thúc lặp)        │
            //  \           /                                          │
            //        │ (+Đúng)                                        │
            //        ▼                                                │
            //  /           \                                          │
            // / A[i] > 0    \   (-Sai)                                │
            ///               \ ───────────────┐                       │
            //\               /                │                       │
            // \             /                 │                       │
            //        │ (+Đúng)                │                       │
            //        ▼                        ▼                       │
            //┌───────────────┐        ┌───────────────┐               │
            //│  B[h] = A[i]  │        │  C[k] = A[i]  │               │
            //└───────┬───────┘        └───────┬───────┘               │
            //        ▼                        ▼                       │
            //┌───────────────┐        ┌───────────────┐               │
            //│   h = h + 1   │        │   k = k + 1   │               │
            //└───────┬───────┘        └───────┬───────┘               │
            //        │                        │                       │
            //        └───────────┬────────────┘                       │
            //                    ▼                                    │
            //            ┌───────────────┐                            │
            //            │   i = i + 1   │                            │
            //            └───────┬───────┘                            │
            //                    │                                    │
            //                    └────────────────────────────────────┘


            Console.Write("NHAP SO PHAN TU: ");
            int n = Convert.ToInt32(Console.ReadLine());

            double[] A = new double[n];
            double[] B = new double[n]; // Dãy chứa các số > 0
            double[] C = new double[n]; // Dãy chứa các số < 0

            int h = 0; // Đếm số lượng phần tử dãy B
            int k = 0; // Đếm số lượng phần tử dãy C

            // 1. Nhập dãy A
            for (int i = 0; i < n; i++)
            {
                Console.Write("NHAP A[" + i.ToString() + "] = ");
                A[i] = Convert.ToDouble(Console.ReadLine());
            }

            // 2. Tách làm 2 dãy B (> 0) và C (< 0)
            for (int i = 0; i < n; i++)
            {
                if (A[i] > 0)
                {
                    B[h] = A[i];
                    h++;
                }
                else if (A[i] < 0)
                {
                    C[k] = A[i];
                    k++;
                }
            }

            // 3. Xuất kết quả
            Console.WriteLine("KET QUA");

            Console.Write("DAY B CAC SO LON HON 0: ");
            if (h == 0)
            {
                Console.WriteLine("KHONG CO SO NAO > 0");
            }
            else
            {
                for (int i = 0; i < h; i++)
                {
                    Console.Write(B[i] + " ");
                }
                Console.WriteLine();
            }

            Console.Write("DAY C CAC SO NHO HON 0: ");
            if (k == 0)
            {
                Console.WriteLine("KHONG CO SO NAO < 0");
            }
            else
            {
                for (int i = 0; i < k; i++)
                {
                    Console.Write(C[i] + " ");
                }
                Console.WriteLine();
            }

            // Bai 2:
            // Phần II: Sắp xếp dãy A tăng dần (Thuật toán Đổi chỗ trực tiếp - Interchange Sort)

            //       (1)
            //        │
            //        ▼
            //┌───────────────┐
            //│     i = 0     │
            //└───────┬───────┘
            //        │
            //        ▼ ◄─────────────────────────────────────────────----─┐
            //  /           \                                              │
            // /  i < n - 1  \   (-Sai)                                    │
            // \             / ─────────────► (2)(Kết thúc lặp)            │
            //  \           /                                              │
            //        │ (+Đúng)                                            │
            //        ▼                                                    │
            //┌───────────────┐                                            │
            //│   j = i + 1   │                                            │
            //└───────┬───────┘                                            │
            //        │                                                    │
            //        ▼ ◄──────────────────────────────----┐               │
            //  /           \                              │               │
            // /    j < n    \   (-Sai)                    │               │
            // \             / ─────────────----┐          │               │
            //  \           /                   │          │               │
            //        │ (+Đúng)                 │          │               │
            //        ▼                         │          │               │
            //  /           \                   │          │               │
            // / A[i] > A[j] \   (-Sai)         │          │               │
            ///               \ ───────┐        │          │               │
            //\               /        │        │          │               │
            // \             /         │        │          │               │
            //        │ (+Đúng)        │        │          │               │
            //        ▼                │        │          │               │
            //┌───────────────┐        │        │          │               │
            //│  TG = A[i]    │        │        │          │               │
            //│  A[i] = A[j]  │        │        │          │               │
            //│  A[j] = TG    │        │        │          │               │
            //└───────┬───────┘        │        │          │               │
            //        │                │        │          │               │
            //        └────────┬───────┘        │          │               │
            //                 ▼                │          │               │
            //         ┌───────────────┐        │          │               │
            //         │   j = j + 1   │        │          │               │
            //         └───────┬───────┘        │          │               │
            //                 │                │          │               │
            //                 └────────────────┘          │               │
            //                                             │               │
            //                 ┌───────────────────────────┘               │
            //                 ▼                                           │
            //         ┌───────────────┐                                   │
            //         │   i = i + 1   │                                   │
            //         └───────┬───────┘                                   │
            //                 │                                           │
            //                 └───────────────────────────────────────────┘

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    if (A[i] > A[j])
                    {
                        double TG = A[i];
                        A[i] = A[j];
                        A[j] = TG;
                    }
                }
            }

            // In dãy A sau khi sắp xếp
            Console.Write("DAY A SAU KHI SAP XEP TANG DAN: ");
            for (int i = 0; i < n; i++)
            {
                Console.Write(A[i].ToString() + " ");
            }
            Console.WriteLine();
            Console.ReadLine();
        }
    }
}
