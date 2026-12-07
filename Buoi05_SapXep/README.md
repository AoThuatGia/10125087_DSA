# Buoi05_SapXep

- Họ tên: Đỗ Mạnh Dũng
- MSV: 10125087
- Lớp: 124251

## Bài đã làm

### Bài tập sắp xếp sinh viên

| Bài | Nội dung |
|---|---|
| 1 | Nhập mã, họ tên và điểm ba môn của sinh viên; tính điểm trung bình và sắp xếp danh sách giảm dần theo điểm trung bình. |
| 2 | Sắp xếp danh sách sinh viên tăng dần theo họ tên, sử dụng phép so sánh chuỗi. |

## Lệnh chạy

```powershell
dotnet run --project .\Buoi05_SapXep\Buoi05_SapXep.csproj
```

Chọn bài 1 hoặc 2 trong menu, sau đó nhập thông tin sinh viên.

## Kết quả chạy

### Bài 1 – Sắp xếp theo điểm trung bình

#### Mã nguồn

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.Write("Số sinh viên: ");
        int n = int.Parse(Console.ReadLine()!);
        Student[] students = new Student[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Mã sinh viên: ");
            students[i].MaSV = Console.ReadLine()!;
            Console.Write("Họ tên: ");
            students[i].HoTen = Console.ReadLine()!;
            Console.Write("Điểm môn 1: ");
            students[i].Diem1 = double.Parse(Console.ReadLine()!);
            Console.Write("Điểm môn 2: ");
            students[i].Diem2 = double.Parse(Console.ReadLine()!);
            Console.Write("Điểm môn 3: ");
            students[i].Diem3 = double.Parse(Console.ReadLine()!);
        }

        for (int i = 0; i < students.Length - 1; i++)
            for (int j = 0; j < students.Length - 1 - i; j++)
                if (students[j].DiemTB < students[j + 1].DiemTB)
                    (students[j], students[j + 1]) = (students[j + 1], students[j]);

        foreach (Student student in students)
            Console.WriteLine($"{student.MaSV} | {student.HoTen} | {student.DiemTB:F2}");
    }
}

struct Student
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB => (Diem1 + Diem2 + Diem3) / 3;
}
```

#### Kết quả

```text
Số sinh viên: 2
Mã sinh viên: 1001
Họ tên: An Nguyễn
Điểm môn 1: 9
Điểm môn 2: 8
Điểm môn 3: 10
Mã sinh viên: 1002
Họ tên: Trần Bình
Điểm môn 1: 7
Điểm môn 2: 7
Điểm môn 3: 8
1001 | An Nguyễn | 9.00
1002 | Trần Bình | 7.33
```

### Bài 2 – Sắp xếp theo họ tên

#### Mã nguồn

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.Write("Số sinh viên: ");
        int n = int.Parse(Console.ReadLine()!);
        Student[] students = new Student[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Mã sinh viên: ");
            students[i].MaSV = Console.ReadLine()!;
            Console.Write("Họ tên: ");
            students[i].HoTen = Console.ReadLine()!;
            Console.Write("Điểm môn 1: ");
            students[i].Diem1 = double.Parse(Console.ReadLine()!);
            Console.Write("Điểm môn 2: ");
            students[i].Diem2 = double.Parse(Console.ReadLine()!);
            Console.Write("Điểm môn 3: ");
            students[i].Diem3 = double.Parse(Console.ReadLine()!);
        }

        for (int i = 0; i < students.Length - 1; i++)
            for (int j = 0; j < students.Length - 1 - i; j++)
                if (string.Compare(students[j].HoTen, students[j + 1].HoTen,
                    StringComparison.CurrentCultureIgnoreCase) > 0)
                    (students[j], students[j + 1]) = (students[j + 1], students[j]);

        foreach (Student student in students)
            Console.WriteLine($"{student.MaSV} | {student.HoTen} | {student.DiemTB:F2}");
    }
}

struct Student
{
    public string MaSV;
    public string HoTen;
    public double Diem1;
    public double Diem2;
    public double Diem3;
    public double DiemTB => (Diem1 + Diem2 + Diem3) / 3;
}
```

#### Kết quả

```text
Số sinh viên: 2
Mã sinh viên: 1002
Họ tên: Trần Bình
Điểm môn 1: 7
Điểm môn 2: 7
Điểm môn 3: 8
Mã sinh viên: 1001
Họ tên: An Nguyễn
Điểm môn 1: 9
Điểm môn 2: 8
Điểm môn 3: 10
1001 | An Nguyễn | 9.00
1002 | Trần Bình | 7.33
```
