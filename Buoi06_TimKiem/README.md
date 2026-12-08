# Buoi06_TimKiem

- Họ tên: Đỗ Mạnh Dũng
- MSV: 10125087
- Lớp: 124251

## Bài đã làm

| Bài | Nội dung |
|---|---|
| 1 | Nhập dãy số nguyên và X; tìm X bằng Linear Search và Binary Search trên dãy đã sắp xếp. |
| 2 | Quản lý sinh viên trong cây nhị phân tìm kiếm (BST) theo mã; lọc sinh viên có ĐiểmTB > 7, tìm theo mã và duyệt theo mã tăng dần. |
| 5 | Bài bổ sung: tìm kiếm trong dãy số bằng Linear Search và Binary Search. |
| 6 | Bài bổ sung: quản lý sinh viên bằng BST, lọc điểm, tìm theo mã và duyệt theo mã tăng dần. |

Bài 1 và Bài 5 dùng chung phần tìm kiếm; Bài 2 và Bài 6 dùng chung phần xử lý BST.

## Lệnh chạy

```powershell
dotnet run --project .\Buoi06_TimKiem\Buoi06_TimKiem.csproj
```

Chọn Bài 1 hoặc 5 để tìm kiếm trong dãy số; chọn Bài 2 hoặc 6 để quản lý sinh viên bằng BST.

## Mã nguồn và kết quả chạy

Các đoạn mã dưới đây được trích từ `Program.cs`. Kết quả của từng bài nằm ngay bên dưới phần mã tương ứng.

### Bài 1 – Tìm kiếm trong dãy số

Mã nguồn đầy đủ của project được đặt tại đây; các phần dùng chung và phần code còn lại cũng để trong mục Bài 1.

```csharp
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
```

```text
Chọn bài: 1
Số phần tử: 5
arr[0] = 8
arr[1] = 1
arr[2] = -3
arr[3] = 8
arr[4] = 8
Nhập X cần tìm: 8
Linear Search: Tìm thấy tại vị trí 0
Dãy sau khi sắp xếp: -3 1 8 8 8
Binary Search: Tìm thấy tại vị trí 2 trong dãy đã sắp xếp
```

### Bài 2 – Quản lý sinh viên bằng BST

```csharp
gocCay = ChenSinhVienVaoCay(gocCay, danhSachSinhVien[i]);

Console.WriteLine("\nSinh viên có ĐiểmTB > 7:");
foreach (SinhVien sinhVien in danhSachSinhVien)
{
    if (sinhVien.DiemTB > 7) InThongTinSinhVien(sinhVien);
}

Console.WriteLine("\nDanh sách theo mã sinh viên tăng dần:");
DuyetCayTheoMaTangDan(gocCay);

int maSinhVienCanTim = int.Parse(Console.ReadLine()!);
NutSinhVien? ketQuaTimKiem = TimSinhVienTheoMa(gocCay, maSinhVienCanTim);
if (ketQuaTimKiem == null) Console.WriteLine("Không tìm thấy sinh viên");
else InThongTinSinhVien(ketQuaTimKiem.SinhVien);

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
```

```text
Chọn bài: 2
Số sinh viên: 3
Sinh viên 1
Mã sinh viên: 1003
Tên: Trần An
Ngày sinh: 01/01/2000
Quê quán: Hà Nội
Lớp: CNTT
Điểm TB: 8.5
Sinh viên 2
Mã sinh viên: 1001
Tên: An Nguyễn
Ngày sinh: 02/02/2001
Quê quán: Hải Phòng
Lớp: KTPM
Điểm TB: 7
Sinh viên 3
Mã sinh viên: 1002
Tên: Bảo Bình
Ngày sinh: 03/03/2002
Quê quán: Đà Nẵng
Lớp: CNTT
Điểm TB: 7.5

Sinh viên có ĐiểmTB > 7:
1003 | Trần An | 01/01/2000 | Hà Nội | CNTT | 8.5
1002 | Bảo Bình | 03/03/2002 | Đà Nẵng | CNTT | 7.5

Danh sách theo mã sinh viên tăng dần:
1001 | An Nguyễn | 02/02/2001 | Hải Phòng | KTPM | 7
1002 | Bảo Bình | 03/03/2002 | Đà Nẵng | CNTT | 7.5
1003 | Trần An | 01/01/2000 | Hà Nội | CNTT | 8.5

Nhập mã sinh viên cần tìm: 1001
1001 | An Nguyễn | 02/02/2001 | Hải Phòng | KTPM | 7
```

### Bài 5 – Tìm kiếm trong dãy số

```csharp
if (luaChon == 1 || luaChon == 5)
```

Khi chọn `5`, chương trình chạy cùng phần Linear Search và Binary Search được trình bày ở Bài 1.

```text
Chọn bài: 5
Số phần tử: 5
arr[0] = 8
arr[1] = 1
arr[2] = -3
arr[3] = 8
arr[4] = 8
Nhập X cần tìm: 8
Linear Search: Tìm thấy tại vị trí 0
Dãy sau khi sắp xếp: -3 1 8 8 8
Binary Search: Tìm thấy tại vị trí 2 trong dãy đã sắp xếp
```

### Bài 6 – Quản lý sinh viên bằng BST

```csharp
else if (luaChon == 2 || luaChon == 6)
```

Khi chọn `6`, chương trình chạy cùng phần thêm, tìm kiếm và duyệt BST được trình bày ở Bài 2.

```text
Chọn bài: 6
Số sinh viên: 3
Sinh viên 1
Mã sinh viên: 1003
Tên: Trần An
Ngày sinh: 01/01/2000
Quê quán: Hà Nội
Lớp: CNTT
Điểm TB: 8.5
Sinh viên 2
Mã sinh viên: 1001
Tên: An Nguyễn
Ngày sinh: 02/02/2001
Quê quán: Hải Phòng
Lớp: KTPM
Điểm TB: 7
Sinh viên 3
Mã sinh viên: 1002
Tên: Bảo Bình
Ngày sinh: 03/03/2002
Quê quán: Đà Nẵng
Lớp: CNTT
Điểm TB: 7.5

Sinh viên có ĐiểmTB > 7:
1003 | Trần An | 01/01/2000 | Hà Nội | CNTT | 8.5
1002 | Bảo Bình | 03/03/2002 | Đà Nẵng | CNTT | 7.5

Danh sách theo mã sinh viên tăng dần:
1001 | An Nguyễn | 02/02/2001 | Hải Phòng | KTPM | 7
1002 | Bảo Bình | 03/03/2002 | Đà Nẵng | CNTT | 7.5
1003 | Trần An | 01/01/2000 | Hà Nội | CNTT | 8.5

Nhập mã sinh viên cần tìm: 1001
1001 | An Nguyễn | 02/02/2001 | Hải Phòng | KTPM | 7
```
