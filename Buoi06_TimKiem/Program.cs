using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("1. Bài cũ: Tìm kiếm trong dãy số");
Console.WriteLine("2. Bài cũ: Quản lý sinh viên bằng BST");
Console.WriteLine("5. Bài 5: Tìm kiếm trong dãy số");
Console.WriteLine("6. Bài 6: Quản lý sinh viên bằng cây nhị phân tìm kiếm");
Console.Write("Chọn bài: ");
int luaChon = int.Parse(Console.ReadLine()!);

if (luaChon == 1 || luaChon == 5)
{
    Console.Write("Số phần tử: ");
    int soLuongPhanTu = int.Parse(Console.ReadLine()!);
    int[] daySo = new int[soLuongPhanTu];
    for (int i = 0; i < soLuongPhanTu; i++)
    {
        Console.Write($"arr[{i}] = ");
        daySo[i] = int.Parse(Console.ReadLine()!);
    }

    Console.Write("Nhập X cần tìm: ");
    int giaTriCanTim = int.Parse(Console.ReadLine()!);
    int viTri = -1;
    for (int i = 0; i < daySo.Length; i++)
    {
        if (daySo[i] == giaTriCanTim)
        {
            viTri = i;
            break;
        }
    }

    Console.WriteLine(viTri == -1
        ? "Linear Search: Không tìm thấy X"
        : $"Linear Search: Tìm thấy tại vị trí {viTri}");

    Array.Sort(daySo);
    int dau = 0, cuoi = daySo.Length - 1;
    viTri = -1;
    while (dau <= cuoi)
    {
        int giua = (dau + cuoi) / 2;
        if (daySo[giua] == giaTriCanTim)
        {
            viTri = giua;
            break;
        }
        if (daySo[giua] < giaTriCanTim) dau = giua + 1;
        else cuoi = giua - 1;
    }

    Console.WriteLine($"Dãy sau khi sắp xếp: {string.Join(" ", daySo)}");
    Console.WriteLine(viTri == -1
        ? "Binary Search: Không tìm thấy X"
        : $"Binary Search: Tìm thấy tại vị trí {viTri} trong dãy đã sắp xếp");
}
else if (luaChon == 2 || luaChon == 6)
{
    Console.Write("Số sinh viên: ");
    int soLuongSinhVien = int.Parse(Console.ReadLine()!);
    SinhVien[] danhSachSinhVien = new SinhVien[soLuongSinhVien];
    NutSinhVien? gocCay = null;

    for (int i = 0; i < soLuongSinhVien; i++)
    {
        Console.WriteLine($"Sinh viên {i + 1}");
        int maSinhVien;
        do
        {
            Console.Write("Mã sinh viên: ");
            maSinhVien = int.Parse(Console.ReadLine()!);
            if (TimSinhVienTheoMa(gocCay, maSinhVien) != null)
                Console.WriteLine("Mã sinh viên đã tồn tại, vui lòng nhập mã khác.");
        } while (TimSinhVienTheoMa(gocCay, maSinhVien) != null);
        danhSachSinhVien[i].MaSV = maSinhVien;
        Console.Write("Tên: ");
        danhSachSinhVien[i].HoTen = Console.ReadLine()!;
        Console.Write("Ngày sinh: ");
        danhSachSinhVien[i].NgaySinh = Console.ReadLine()!;
        Console.Write("Quê quán: ");
        danhSachSinhVien[i].QueQuan = Console.ReadLine()!;
        Console.Write("Lớp: ");
        danhSachSinhVien[i].Lop = Console.ReadLine()!;
        Console.Write("Điểm TB: ");
        danhSachSinhVien[i].DiemTB = double.Parse(Console.ReadLine()!);

        gocCay = ChenSinhVienVaoCay(gocCay, danhSachSinhVien[i]);
    }

    Console.WriteLine("\nSinh viên có ĐiểmTB > 7:");
    foreach (SinhVien sinhVien in danhSachSinhVien)
    {
        if (sinhVien.DiemTB > 7) InThongTinSinhVien(sinhVien);
    }

    Console.WriteLine("\nDanh sách theo mã sinh viên tăng dần:");
    DuyetCayTheoMaTangDan(gocCay);

    Console.Write("\nNhập mã sinh viên cần tìm: ");
    int maSinhVienCanTim = int.Parse(Console.ReadLine()!);
    NutSinhVien? ketQuaTimKiem = TimSinhVienTheoMa(gocCay, maSinhVienCanTim);
    if (ketQuaTimKiem == null) Console.WriteLine("Không tìm thấy sinh viên");
    else InThongTinSinhVien(ketQuaTimKiem.SinhVien);
}

static NutSinhVien ChenSinhVienVaoCay(NutSinhVien? nut, SinhVien sinhVien)
{
    if (nut == null) return new NutSinhVien(sinhVien);
    if (sinhVien.MaSV < nut.SinhVien.MaSV) nut.NutTrai = ChenSinhVienVaoCay(nut.NutTrai, sinhVien);
    else if (sinhVien.MaSV > nut.SinhVien.MaSV) nut.NutPhai = ChenSinhVienVaoCay(nut.NutPhai, sinhVien);
    return nut;
}

static NutSinhVien? TimSinhVienTheoMa(NutSinhVien? nut, int maSinhVienCanTim)
{
    if (nut == null || nut.SinhVien.MaSV == maSinhVienCanTim) return nut;
    return maSinhVienCanTim < nut.SinhVien.MaSV ? TimSinhVienTheoMa(nut.NutTrai, maSinhVienCanTim) : TimSinhVienTheoMa(nut.NutPhai, maSinhVienCanTim);
}

static void DuyetCayTheoMaTangDan(NutSinhVien? nut)
{
    if (nut == null) return;
    DuyetCayTheoMaTangDan(nut.NutTrai);
    InThongTinSinhVien(nut.SinhVien);
    DuyetCayTheoMaTangDan(nut.NutPhai);
}

static void InThongTinSinhVien(SinhVien sinhVien)
{
    Console.WriteLine($"{sinhVien.MaSV} | {sinhVien.HoTen} | {sinhVien.NgaySinh} | " +
                      $"{sinhVien.QueQuan} | {sinhVien.Lop} | {sinhVien.DiemTB}");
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

class NutSinhVien(SinhVien sinhVien)
{
    public SinhVien SinhVien = sinhVien;
    public NutSinhVien? NutTrai;
    public NutSinhVien? NutPhai;
}
