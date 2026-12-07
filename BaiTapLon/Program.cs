using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n1. Quản lý danh bạ");
    Console.WriteLine("2. Quản lý sinh viên bằng cây nhị phân tìm kiếm");
    Console.WriteLine("0. Thoát");
    Console.Write("Chọn: ");
    int choice = int.Parse(Console.ReadLine()!);
    if (choice == 0) break;
    if (choice == 1) ManageContacts();
    else if (choice == 2) ManageStudents();
}

static void ManageContacts()
{
    List<Contact> contacts = new();
    while (true)
    {
        Console.WriteLine("\n1. Thêm  2. Hiển thị  3. Tìm tuyến tính");
        Console.WriteLine("4. Sắp xếp và tìm nhị phân theo tên  5. Xóa  0. Quay lại");
        Console.Write("Chọn: ");
        int choice = int.Parse(Console.ReadLine()!);
        if (choice == 0) return;

        if (choice == 1)
        {
            Console.Write("Tên: ");
            string name = Console.ReadLine()!;
            Console.Write("Số điện thoại: ");
            string phone = Console.ReadLine()!;
            contacts.Add(new Contact(name, phone));
        }
        else if (choice == 2)
        {
            PrintContacts(contacts);
        }
        else if (choice == 3)
        {
            Console.Write("Nhập tên hoặc số điện thoại: ");
            string key = Console.ReadLine()!;
            foreach (Contact contact in contacts)
            {
                if (contact.Name == key || contact.Phone == key) PrintContact(contact);
            }
        }
        else if (choice == 4)
        {
            for (int i = 0; i < contacts.Count - 1; i++)
            {
                for (int j = 0; j < contacts.Count - 1 - i; j++)
                {
                    if (string.Compare(contacts[j].Name, contacts[j + 1].Name,
                        StringComparison.CurrentCultureIgnoreCase) > 0)
                    {
                        (contacts[j], contacts[j + 1]) = (contacts[j + 1], contacts[j]);
                    }
                }
            }

            Console.Write("Nhập tên cần tìm: ");
            string name = Console.ReadLine()!;
            int left = 0, right = contacts.Count - 1, position = -1;
            while (left <= right)
            {
                int middle = (left + right) / 2;
                int compare = string.Compare(contacts[middle].Name, name, StringComparison.CurrentCultureIgnoreCase);
                if (compare == 0)
                {
                    position = middle;
                    break;
                }
                if (compare < 0) left = middle + 1;
                else right = middle - 1;
            }

            if (position == -1) Console.WriteLine("Không tìm thấy người dùng");
            else PrintContact(contacts[position]);
        }
        else if (choice == 5)
        {
            Console.Write("Nhập số điện thoại cần xóa: ");
            string phone = Console.ReadLine()!;
            int removed = contacts.RemoveAll(contact => contact.Phone == phone);
            Console.WriteLine(removed == 0 ? "Không tìm thấy người dùng" : "Đã xóa người dùng");
        }
    }
}

static void ManageStudents()
{
    StudentNode? root = null;
    while (true)
    {
        Console.WriteLine("\n1. Thêm  2. Tìm  3. Xóa  4. Hiển thị theo mã tăng dần  0. Quay lại");
        Console.Write("Chọn: ");
        int choice = int.Parse(Console.ReadLine()!);
        if (choice == 0) return;

        if (choice == 1)
        {
            Student student = ReadStudent();
            if (FindStudent(root, student.MaSV) != null)
            {
                Console.WriteLine("Mã sinh viên đã tồn tại");
            }
            else
            {
                root = Insert(root, student);
            }
        }
        else if (choice == 2)
        {
            Console.Write("Mã sinh viên cần tìm: ");
            int id = int.Parse(Console.ReadLine()!);
            StudentNode? result = FindStudent(root, id);
            if (result == null) Console.WriteLine("Không tìm thấy sinh viên");
            else PrintStudent(result.Student);
        }
        else if (choice == 3)
        {
            Console.Write("Mã sinh viên cần xóa: ");
            int id = int.Parse(Console.ReadLine()!);
            if (FindStudent(root, id) == null) Console.WriteLine("Không tìm thấy sinh viên");
            else
            {
                root = Delete(root, id);
                Console.WriteLine("Đã xóa sinh viên");
            }
        }
        else if (choice == 4)
        {
            PrintStudentsInOrder(root);
        }
    }
}

static void PrintContacts(List<Contact> contacts)
{
    foreach (Contact contact in contacts) PrintContact(contact);
}

static void PrintContact(Contact contact)
{
    Console.WriteLine($"{contact.Name} | {contact.Phone}");
}

static Student ReadStudent()
{
    Console.Write("Mã sinh viên: ");
    int id = int.Parse(Console.ReadLine()!);
    Console.Write("Tên sinh viên: ");
    string name = Console.ReadLine()!;
    Console.Write("Điểm trung bình: ");
    double average = double.Parse(Console.ReadLine()!);
    return new Student(id, name, average);
}

static StudentNode Insert(StudentNode? node, Student student)
{
    if (node == null) return new StudentNode(student);
    if (student.MaSV < node.Student.MaSV) node.Left = Insert(node.Left, student);
    else node.Right = Insert(node.Right, student);
    return node;
}

static StudentNode? FindStudent(StudentNode? node, int id)
{
    if (node == null || node.Student.MaSV == id) return node;
    return id < node.Student.MaSV
        ? FindStudent(node.Left, id)
        : FindStudent(node.Right, id);
}

static StudentNode? Delete(StudentNode? node, int id)
{
    if (node == null) return null;
    if (id < node.Student.MaSV) node.Left = Delete(node.Left, id);
    else if (id > node.Student.MaSV) node.Right = Delete(node.Right, id);
    else
    {
        if (node.Left == null) return node.Right;
        if (node.Right == null) return node.Left;

        StudentNode successor = node.Right;
        while (successor.Left != null) successor = successor.Left;
        node.Student = successor.Student;
        node.Right = Delete(node.Right, successor.Student.MaSV);
    }

    return node;
}

static void PrintStudentsInOrder(StudentNode? node)
{
    if (node == null) return;
    PrintStudentsInOrder(node.Left);
    PrintStudent(node.Student);
    PrintStudentsInOrder(node.Right);
}

static void PrintStudent(Student student)
{
    Console.WriteLine($"{student.MaSV} | {student.Ten} | {student.DiemTB}");
}

record Contact(string Name, string Phone);
record Student(int MaSV, string Ten, double DiemTB);

class StudentNode(Student student)
{
    public Student Student = student;
    public StudentNode? Left;
    public StudentNode? Right;
}
