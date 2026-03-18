using System;
using System.Collections.Generic;

class Student
{
    public int Id;
    public string Name;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<Student> students = new List<Student> {
            new Student { Id = 101, Name = "Hoang" },
            new Student { Id = 102, Name = "Tuan" }
        };
        Console.Write("Nhap ID can xoa: ");
        int id = int.Parse(Console.ReadLine());
        students.RemoveAll(s => s.Id == id);
        Console.WriteLine("Da cap nhat danh sach.");
    }
}