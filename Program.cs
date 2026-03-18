using System;
using System.Collections.Generic;
using System.Linq;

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
            new Student { Id = 1, Name = "Hoang" },
            new Student { Id = 2, Name = "Lan" }
        };
        Console.Write("Nhap ten tim kiem: ");
        string search = Console.ReadLine();
        var result = students.Where(s => s.Name.Equals(search, StringComparison.OrdinalIgnoreCase));
        foreach (var s in result) Console.WriteLine($"Tim thay: ID {s.Id} - {s.Name}");
    }
}