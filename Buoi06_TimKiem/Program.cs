using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("1. Tìm kiếm trong dãy số");
Console.WriteLine("2. Quản lý sinh viên bằng cây nhị phân tìm kiếm");
Console.Write("Chọn bài: ");
int choice = int.Parse(Console.ReadLine()!);

if (choice == 1)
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
else if (choice == 2)
{
    Console.Write("Số sinh viên: ");
    int n = int.Parse(Console.ReadLine()!);
    Student[] students = new Student[n];
    StudentNode? root = null;

    for (int i = 0; i < n; i++)
    {
        Console.WriteLine($"Sinh viên {i + 1}");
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

    Console.WriteLine("\nSinh viên có ĐiểmTB > 7:");
    foreach (Student student in students)
    {
        if (student.DiemTB > 7) PrintStudent(student);
    }

    Console.WriteLine("\nDanh sách theo mã sinh viên tăng dần:");
    PrintInOrder(root);

    Console.Write("\nNhập mã sinh viên cần tìm: ");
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
