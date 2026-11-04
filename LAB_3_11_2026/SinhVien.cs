using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_3_11_2026
{
    public class SinhVien
    {
        public string HoTen { get; set; }
        public string Que { get; set; }
        public double Toan { get; set; }
        public double Ly { get; set; }
        public double Hoa { get; set; }
        public double DTB { get; set; }

        // khởi tạo đối tượng để sử dụng
        public SinhVien(String HoTen, string Que, double Toan, double Ly, double Hoa )
        {
            this. HoTen = HoTen;
            this.Que = Que;
            this.Toan = Toan;
            this.Ly = Ly;
            this.Hoa = Hoa;
        }

        // Khai báo hàm tính toán
        public void DiemTrungBinh(SinhVien sv1 )
        {
            sv1.DTB = (sv1.Toan + sv1.Ly + sv1.Hoa)/3;
        }
        // hàm in ra màn hình
        public void InDanhSach(SinhVien sv1 )
        {
            Console.WriteLine("Tên sinh viên" + sv1.HoTen + "Diem Toan" + sv1.Toan + "Diem Ly" + sv1.Ly + "Diem Hoa" + sv1.Hoa + "Diem Trung Binh" + sv1.DTB);
        }
        

        

    }
}
