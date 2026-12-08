using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n1. Bài 1: Sắp xếp sinh viên theo điểm trung bình");
    Console.WriteLine("2. Bài 2: Sắp xếp sinh viên theo họ tên");
    Console.WriteLine("\n3. Bài 3: Sắp xếp dãy số nguyên");
    Console.WriteLine("4. Bài 4: Quản lý sinh viên (sắp xếp)");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");
    int luaChon = int.Parse(Console.ReadLine()!);
    if (luaChon == 0) break;

    if (luaChon == 1 || luaChon == 2)
    {
        SapXepSinhVienCoBan(luaChon);
        continue;
    }

    if (luaChon == 3)
    {
        Console.Write("Số phần tử: ");
        int soLuong = int.Parse(Console.ReadLine()!);
        int[] daySo = new int[soLuong];
        for (int i = 0; i < soLuong; i++)
        {
            Console.Write($"arr[{i}] = ");
            daySo[i] = int.Parse(Console.ReadLine()!);
        }

        Console.WriteLine("1. Bubble Sort  2. Insertion Sort  3. Selection Sort");
        Console.Write("Chọn thuật toán: ");
        int thuatToan = int.Parse(Console.ReadLine()!);
        if (thuatToan == 1) SapXepNoiBot(daySo);
        else if (thuatToan == 2) SapXepChen(daySo);
        else if (thuatToan == 3) SapXepChon(daySo);
        else
        {
            Console.WriteLine("Thuật toán không hợp lệ");
            continue;
        }

        Console.WriteLine($"Dãy sau khi sắp xếp: {string.Join(" ", daySo)}");
        continue;
    }

    if (luaChon != 4)
    {
        Console.WriteLine("Lựa chọn không hợp lệ");
        continue;
    }

    Console.Write("Số sinh viên: ");
    int soLuongSinhVien = int.Parse(Console.ReadLine()!);
    SinhVien[] danhSachSinhVien = new SinhVien[soLuongSinhVien];
    for (int i = 0; i < soLuongSinhVien; i++)
    {
        Console.WriteLine($"Sinh viên {i + 1}");
        Console.Write("Mã sinh viên: ");
        danhSachSinhVien[i].MaSV = int.Parse(Console.ReadLine()!);
        Console.Write("Họ tên: ");
        danhSachSinhVien[i].HoTen = Console.ReadLine()!;
        Console.Write("Ngày sinh: ");
        danhSachSinhVien[i].NgaySinh = Console.ReadLine()!;
        Console.Write("Quê quán: ");
        danhSachSinhVien[i].QueQuan = Console.ReadLine()!;
        Console.Write("Lớp: ");
        danhSachSinhVien[i].Lop = Console.ReadLine()!;
        Console.Write("Điểm TB: ");
        danhSachSinhVien[i].DiemTB = double.Parse(Console.ReadLine()!);
    }

    Console.WriteLine("1. Sắp xếp theo Tên  2. Theo MaSV tăng dần  3. Theo ĐiểmTB giảm dần");
    Console.Write("Chọn tiêu chí: ");
    int tieuChiSapXep = int.Parse(Console.ReadLine()!);
    if (tieuChiSapXep < 1 || tieuChiSapXep > 3)
    {
        Console.WriteLine("Tiêu chí không hợp lệ");
        continue;
    }

    for (int i = 0; i < danhSachSinhVien.Length - 1; i++)
    {
        for (int j = 0; j < danhSachSinhVien.Length - 1 - i; j++)
        {
            bool canDoiCho = tieuChiSapXep switch
            {
                1 => string.Compare(danhSachSinhVien[j].HoTen, danhSachSinhVien[j + 1].HoTen,
                    StringComparison.CurrentCultureIgnoreCase) > 0,
                2 => danhSachSinhVien[j].MaSV > danhSachSinhVien[j + 1].MaSV,
                3 => danhSachSinhVien[j].DiemTB < danhSachSinhVien[j + 1].DiemTB,
                _ => false
            };
            if (canDoiCho)
            {
                (danhSachSinhVien[j], danhSachSinhVien[j + 1]) = (danhSachSinhVien[j + 1], danhSachSinhVien[j]);
            }
        }
    }

    Console.WriteLine("\nMã SV | Họ tên | Ngày sinh | Quê quán | Lớp | Điểm TB");
    foreach (SinhVien sinhVien in danhSachSinhVien)
    {
        Console.WriteLine($"{sinhVien.MaSV} | {sinhVien.HoTen} | {sinhVien.NgaySinh} | " +
                          $"{sinhVien.QueQuan} | {sinhVien.Lop} | {sinhVien.DiemTB}");
    }
}

static void SapXepSinhVienCoBan(int tieuChiSapXep)
{
    Console.Write("Số sinh viên: ");
    int soLuong = int.Parse(Console.ReadLine()!);
    SinhVienCoBan[] danhSachSinhVien = new SinhVienCoBan[soLuong];
    for (int i = 0; i < danhSachSinhVien.Length; i++)
    {
        Console.WriteLine($"Sinh viên {i + 1}");
        Console.Write("Mã sinh viên: ");
        danhSachSinhVien[i].MaSV = Console.ReadLine()!;
        Console.Write("Họ tên: ");
        danhSachSinhVien[i].HoTen = Console.ReadLine()!;
        Console.Write("Điểm môn 1: ");
        danhSachSinhVien[i].Diem1 = double.Parse(Console.ReadLine()!);
        Console.Write("Điểm môn 2: ");
        danhSachSinhVien[i].Diem2 = double.Parse(Console.ReadLine()!);
        Console.Write("Điểm môn 3: ");
        danhSachSinhVien[i].Diem3 = double.Parse(Console.ReadLine()!);
    }

    for (int i = 0; i < danhSachSinhVien.Length - 1; i++)
    {
        for (int j = 0; j < danhSachSinhVien.Length - 1 - i; j++)
        {
            bool canDoiCho = tieuChiSapXep == 1
                ? danhSachSinhVien[j].DiemTB < danhSachSinhVien[j + 1].DiemTB
                : string.Compare(danhSachSinhVien[j].HoTen, danhSachSinhVien[j + 1].HoTen,
                    StringComparison.CurrentCultureIgnoreCase) > 0;
            if (canDoiCho)
                (danhSachSinhVien[j], danhSachSinhVien[j + 1]) = (danhSachSinhVien[j + 1], danhSachSinhVien[j]);
        }
    }

    Console.WriteLine("\nMã SV | Họ tên | Điểm 1 | Điểm 2 | Điểm 3 | Điểm TB");
    foreach (SinhVienCoBan sinhVien in danhSachSinhVien)
    {
        Console.WriteLine($"{sinhVien.MaSV} | {sinhVien.HoTen} | {sinhVien.Diem1} | " +
                          $"{sinhVien.Diem2} | {sinhVien.Diem3} | {sinhVien.DiemTB:F2}");
    }
}

static void SapXepNoiBot(int[] daySo)
{
    for (int i = 0; i < daySo.Length - 1; i++)
        for (int j = 0; j < daySo.Length - 1 - i; j++)
            if (daySo[j] > daySo[j + 1])
                (daySo[j], daySo[j + 1]) = (daySo[j + 1], daySo[j]);
}

static void SapXepChen(int[] daySo)
{
    for (int i = 1; i < daySo.Length; i++)
    {
        int giaTri = daySo[i];
        int j = i - 1;
        while (j >= 0 && daySo[j] > giaTri)
        {
            daySo[j + 1] = daySo[j];
            j--;
        }
        daySo[j + 1] = giaTri;
    }
}

static void SapXepChon(int[] daySo)
{
    for (int i = 0; i < daySo.Length - 1; i++)
    {
        int viTriNhoNhat = i;
        for (int j = i + 1; j < daySo.Length; j++)
            if (daySo[j] < daySo[viTriNhoNhat]) viTriNhoNhat = j;
        (daySo[i], daySo[viTriNhoNhat]) = (daySo[viTriNhoNhat], daySo[i]);
    }
}

struct SinhVienCoBan
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB => (Diem1 + Diem2 + Diem3) / 3;
}

struct SinhVien
{
    public int MaSV;
    public string HoTen;
    public string NgaySinh;
    public string QueQuan;
    public string Lop;
    public double DiemTB;
}
