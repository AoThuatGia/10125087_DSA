# Buoi05_SapXep

- Họ tên: Đỗ Mạnh Dũng
- MSV: 10125087
- Lớp: 124251

## Bài đã làm

| Bài | Nội dung |
|---|---|
| 1 | Nhập mã sinh viên, họ tên và điểm ba môn; tính điểm trung bình và sắp xếp giảm dần theo điểm trung bình. |
| 2 | Nhập mã sinh viên, họ tên và điểm ba môn; sắp xếp tăng dần theo họ tên. |
| 3 | Nhập dãy số nguyên, sắp xếp tăng dần bằng Bubble Sort, Insertion Sort hoặc Selection Sort. |
| 4 | Nhập danh sách sinh viên gồm mã, tên, ngày sinh, quê quán, lớp, điểm trung bình; sắp xếp theo tên, mã tăng dần hoặc điểm trung bình giảm dần. |

## Lệnh chạy

```powershell
dotnet run --project .\Buoi05_SapXep\Buoi05_SapXep.csproj
```

Chọn bài từ menu (1–4). Bài 3 yêu cầu chọn thuật toán; Bài 4 yêu cầu chọn tiêu chí sắp xếp.

## Mã nguồn và kết quả chạy

Các đoạn mã dưới đây được trích từ `Program.cs`. Kết quả của từng bài nằm ngay bên dưới phần mã tương ứng.

### Bài 1 – Sắp xếp theo điểm trung bình giảm dần

Mã nguồn đầy đủ của project được đặt tại đây; các phần dùng chung và phần code còn lại cũng để trong mục Bài 1.

```csharp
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
```

```text
Chọn: 1
Số sinh viên: 2
Sinh viên 1
Mã sinh viên: SV02
Họ tên: Trần Bình
Điểm môn 1: 8
Điểm môn 2: 8
Điểm môn 3: 8
Sinh viên 2
Mã sinh viên: SV01
Họ tên: An Nguyễn
Điểm môn 1: 6
Điểm môn 2: 6
Điểm môn 3: 6

Mã SV | Họ tên | Điểm 1 | Điểm 2 | Điểm 3 | Điểm TB
SV02 | Trần Bình | 8 | 8 | 8 | 8.00
SV01 | An Nguyễn | 6 | 6 | 6 | 6.00
```

### Bài 2 – Sắp xếp theo họ tên

```csharp
bool canDoiCho = tieuChiSapXep == 1
    ? danhSachSinhVien[j].DiemTB < danhSachSinhVien[j + 1].DiemTB
    : string.Compare(danhSachSinhVien[j].HoTen, danhSachSinhVien[j + 1].HoTen,
        StringComparison.CurrentCultureIgnoreCase) > 0;
if (canDoiCho)
    (danhSachSinhVien[j], danhSachSinhVien[j + 1]) = (danhSachSinhVien[j + 1], danhSachSinhVien[j]);
```

```text
Chọn: 2
Số sinh viên: 2
Sinh viên 1
Mã sinh viên: SV02
Họ tên: Trần Bình
Điểm môn 1: 8
Điểm môn 2: 7
Điểm môn 3: 9
Sinh viên 2
Mã sinh viên: SV01
Họ tên: An Nguyễn
Điểm môn 1: 9
Điểm môn 2: 9
Điểm môn 3: 9

Mã SV | Họ tên | Điểm 1 | Điểm 2 | Điểm 3 | Điểm TB
SV01 | An Nguyễn | 9 | 9 | 9 | 9.00
SV02 | Trần Bình | 8 | 7 | 9 | 8.00
```

### Bài 3 – Sắp xếp dãy số nguyên

```csharp
if (thuatToan == 1) SapXepNoiBot(daySo);
else if (thuatToan == 2) SapXepChen(daySo);
else if (thuatToan == 3) SapXepChon(daySo);
else
{
    Console.WriteLine("Thuật toán không hợp lệ");
    continue;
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
```

```text
Chọn: 3
Số phần tử: 5
arr[0] = 8
arr[1] = -2
arr[2] = 8
arr[3] = 0
arr[4] = 4
1. Bubble Sort  2. Insertion Sort  3. Selection Sort
Chọn thuật toán: 1
Dãy sau khi sắp xếp: -2 0 4 8 8
```

### Bài 4 – Sắp xếp danh sách sinh viên

```csharp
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
```

```text
Chọn: 4
Số sinh viên: 2
Sinh viên 1
Mã sinh viên: 1002
Họ tên: Trần Bình
Ngày sinh: 01/01/2000
Quê quán: Hà Nội
Lớp: CNTT
Điểm TB: 8
Sinh viên 2
Mã sinh viên: 1001
Họ tên: An Nguyễn
Ngày sinh: 02/02/2001
Quê quán: Hải Phòng
Lớp: KTPM
Điểm TB: 9
1. Sắp xếp theo Tên  2. Theo MaSV tăng dần  3. Theo ĐiểmTB giảm dần
Chọn tiêu chí: 2
Mã SV | Họ tên | Ngày sinh | Quê quán | Lớp | Điểm TB
1001 | An Nguyễn | 02/02/2001 | Hải Phòng | KTPM | 9
1002 | Trần Bình | 01/01/2000 | Hà Nội | CNTT | 8
```
