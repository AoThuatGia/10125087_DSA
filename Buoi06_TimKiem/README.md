# Buoi06_TimKiem

- Họ tên: Đỗ Mạnh Dũng
- MSV: 10125087
- Lớp: 124251

## Bài đã làm

### Bài tập tìm kiếm

| Bài | Nội dung |
|---|---|
| 1 | Nhập dãy số nguyên và X; tìm bằng Linear Search và Binary Search trên dãy đã sắp xếp, thông báo vị trí hoặc không tìm thấy. |
| 2 | Quản lý sinh viên với thông tin mã, tên, ngày sinh, quê quán, lớp và điểm trung bình; in sinh viên có ĐiểmTB > 7, tìm theo mã bằng BST và duyệt theo mã tăng dần. |

## Lệnh chạy

```powershell
dotnet run --project .\Buoi06_TimKiem\Buoi06_TimKiem.csproj
```

Chọn bài 1 hoặc 2 trong menu.

## Kết quả chạy

### Bài 1 – Tìm kiếm trong dãy số

#### Mã nguồn

```csharp
using System;

class Program
{
    static void Main()
    {
        Console.Write("Số phần tử: ");
        int n = int.Parse(Console.ReadLine()!);
        int[] numbers = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            numbers[i] = int.Parse(Console.ReadLine()!);
        }

        Console.Write("Nhập X cần tìm: ");
        int x = int.Parse(Console.ReadLine()!);
        int position = -1;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == x)
            {
                position = i;
                break;
            }
        }

        Console.WriteLine(position == -1
            ? "Linear Search: Không tìm thấy X"
            : $"Linear Search: Tìm thấy tại vị trí {position}");

        Array.Sort(numbers);
        int left = 0, right = numbers.Length - 1;
        position = -1;
        while (left <= right)
        {
            int middle = (left + right) / 2;
            if (numbers[middle] == x)
            {
                position = middle;
                break;
            }
            if (numbers[middle] < x) left = middle + 1;
            else right = middle - 1;
        }

        Console.WriteLine($"Dãy sau khi sắp xếp: {string.Join(" ", numbers)}");
        Console.WriteLine(position == -1
            ? "Binary Search: Không tìm thấy X"
            : $"Binary Search: Tìm thấy tại vị trí {position} trong dãy đã sắp xếp");
    }
}
```

#### Kết quả

```text
Số phần tử: 4
arr[0] = 8
arr[1] = 1
arr[2] = 9
arr[3] = 8
Nhập X cần tìm: 8
Linear Search: Tìm thấy tại vị trí 0
Dãy sau khi sắp xếp: 1 8 8 9
Binary Search: Tìm thấy tại vị trí 1 trong dãy đã sắp xếp
```

### Bài 2 – Tìm sinh viên bằng BST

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
        StudentNode? root = null;

        for (int i = 0; i < n; i++)
        {
            Console.Write("Mã sinh viên: ");
            students[i].MaSV = int.Parse(Console.ReadLine()!);
            Console.Write("Tên: ");
            students[i].Ten = Console.ReadLine()!;
            Console.Write("Ngày sinh: ");
            students[i].NgaySinh = Console.ReadLine()!;
            Console.Write("Quê quán: ");
            students[i].QueQuan = Console.ReadLine()!;
            Console.Write("Lớp: ");
            students[i].Lop = Console.ReadLine()!;
            Console.Write("Điểm TB: ");
            students[i].DiemTB = double.Parse(Console.ReadLine()!);
            root = Insert(root, students[i]);
        }

        Console.WriteLine("Sinh viên có ĐiểmTB > 7:");
        foreach (Student student in students)
            if (student.DiemTB > 7) PrintStudent(student);

        Console.WriteLine("Danh sách theo mã sinh viên tăng dần:");
        PrintInOrder(root);

        Console.Write("Nhập mã sinh viên cần tìm: ");
        int id = int.Parse(Console.ReadLine()!);
        StudentNode? result = Find(root, id);
        if (result == null) Console.WriteLine("Không tìm thấy sinh viên");
        else PrintStudent(result.Student);
    }

    static StudentNode Insert(StudentNode? node, Student student)
    {
        if (node == null) return new StudentNode(student);
        if (student.MaSV < node.Student.MaSV) node.Left = Insert(node.Left, student);
        else if (student.MaSV > node.Student.MaSV) node.Right = Insert(node.Right, student);
        return node;
    }

    static StudentNode? Find(StudentNode? node, int id)
    {
        if (node == null || node.Student.MaSV == id) return node;
        return id < node.Student.MaSV ? Find(node.Left, id) : Find(node.Right, id);
    }

    static void PrintInOrder(StudentNode? node)
    {
        if (node == null) return;
        PrintInOrder(node.Left);
        PrintStudent(node.Student);
        PrintInOrder(node.Right);
    }

    static void PrintStudent(Student student)
    {
        Console.WriteLine($"{student.MaSV} | {student.Ten} | {student.NgaySinh} | " +
                          $"{student.QueQuan} | {student.Lop} | {student.DiemTB}");
    }
}

struct Student
{
    public int MaSV;
    public string Ten;
    public string NgaySinh;
    public string QueQuan;
    public string Lop;
    public double DiemTB;
}

class StudentNode(Student student)
{
    public Student Student = student;
    public StudentNode? Left;
    public StudentNode? Right;
}
```

#### Kết quả

```text
Số sinh viên: 2
Mã sinh viên: 1002
Tên: Trần Bình
Ngày sinh: 01/01/2000
Quê quán: Hà Nội
Lớp: CNTT
Điểm TB: 8
Mã sinh viên: 1001
Tên: An Nguyễn
Ngày sinh: 02/02/2001
Quê quán: Hà Nội
Lớp: CNTT
Điểm TB: 7
Sinh viên có ĐiểmTB > 7:
1002 | Trần Bình | 01/01/2000 | Hà Nội | CNTT | 8
Danh sách theo mã sinh viên tăng dần:
1001 | An Nguyễn | 02/02/2001 | Hà Nội | CNTT | 7
1002 | Trần Bình | 01/01/2000 | Hà Nội | CNTT | 8
Nhập mã sinh viên cần tìm: 1001
1001 | An Nguyễn | 02/02/2001 | Hà Nội | CNTT | 7
```
