using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_3_11_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so thanh vien");
            int n = Convert.ToInt32(Console.ReadLine());
            List<SinhVien> DSSV = new List<SinhVien>();

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap ten nguoi thu " + i.ToString() + ":");
                string HT = Console.ReadLine();

                Console.WriteLine("Nhap Que Quan");
                string QQ = Console.ReadLine();

                Console.WriteLine("Nhap Diem Ly");
                double DL = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Nhap Diem Hoa");
                double DH = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Nhap Diem Toan");
                double DT = Convert.ToDouble(Console.ReadLine());

                SinhVien sv1 = new SinhVien(HT, QQ, DL, DH, DT);
                DSSV.Add(sv1);

            }

        }
    }
}
