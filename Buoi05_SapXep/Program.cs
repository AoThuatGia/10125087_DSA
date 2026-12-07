using System;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n1. Sắp xếp sinh viên theo điểm trung bình giảm dần");
    Console.WriteLine("2. Sắp xếp sinh viên theo họ tên");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");
    int choice = int.Parse(Console.ReadLine()!);
    if (choice == 0) break;

    Console.Write("Số sinh viên: ");
    int n = int.Parse(Console.ReadLine()!);
    Student[] students = new Student[n];
    for (int i = 0; i < n; i++)
    {
        Console.WriteLine($"Sinh viên {i + 1}");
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
    {
        for (int j = 0; j < students.Length - 1 - i; j++)
        {
            bool doiCho = choice == 1
                ? students[j].DiemTB < students[j + 1].DiemTB
                : string.Compare(students[j].HoTen, students[j + 1].HoTen,
                    StringComparison.CurrentCultureIgnoreCase) > 0;
            if (doiCho)
            {
                (students[j], students[j + 1]) = (students[j + 1], students[j]);
            }
        }
    }

    Console.WriteLine("\nMã SV | Họ tên | Điểm 1 | Điểm 2 | Điểm 3 | Điểm TB");
    foreach (Student student in students)
    {
        Console.WriteLine($"{student.MaSV} | {student.HoTen} | {student.Diem1} | " +
                          $"{student.Diem2} | {student.Diem3} | {student.DiemTB:F2}");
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
