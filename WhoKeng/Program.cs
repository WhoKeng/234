using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhoKeng
{
    class Date
    {
        static int[] NgayTrongNamNhuan = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        static int[] NgayTrongNamKhongNhuan = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        int Ngay, Thang, Nam;
        public Date(int x = 1, int y = 1, int z = 1)
        {
            Ngay = x;
            Thang = y;
            Nam = z;
        }

        public void NhapNgayThangNam()
        {
            Console.WriteLine("Nhap Ngay: ");
            Ngay = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap Thang: ");
            Thang = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap Nam: ");
            Nam = int.Parse(Console.ReadLine());
        }

        public bool IsValidDate()
        {
            if (Nam < 1)
            {
                return false;
            }
            else
            {
                if (Thang < 1 || Thang > 12)
                {
                    return false;
                }
                else
                {
                    bool NamNhuan = (Nam % 4 == 0 && Nam % 100 != 0) || (Nam % 400 == 0);
                    if (NamNhuan)
                    {
                        if (Ngay < 1 || Ngay > NgayTrongNamNhuan[Thang - 1])
                        {
                            return false;
                        }
                        return true;
                    }
                    else
                    {
                        if (Ngay < 1 || Ngay > NgayTrongNamKhongNhuan[Thang - 1])
                        {
                            return false;
                        }
                        return true;
                    }
                }
            }
        }

        public int getNgay()
        {
            return Ngay;
        }

        public int getThang()
        {
            return Thang;
        }

        public int getNam()
        {
            return Nam;
        }
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Nhap 1 ngay bat ky de kiem tra tinh hop le: ");
            Date NgayHD = new Date();
            NgayHD.NhapNgayThangNam();
            if (NgayHD.IsValidDate())
            {
                Console.WriteLine($"Ngay {NgayHD.getNgay()}/{NgayHD.getThang()}/{NgayHD.getNam()} la 1 ngay hop le!");
            }
            else
            {
                Console.WriteLine($"Ngay {NgayHD.getNgay()}/{NgayHD.getThang()}/{NgayHD.getNam()} la 1 ngay khong hop le!");
            }
        }
    }
}
