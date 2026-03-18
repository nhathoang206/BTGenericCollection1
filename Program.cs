using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name;
    public double Score;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<Student> students = new List<Student> {
            new Student { Name = "Hoang", Score = 9.5 },
            new Student { Name = "Minh", Score = 8.0 },
            new Student { Name = "Hai", Score = 9.8 }
        };
        var top = students.OrderByDescending(s => s.Score).First();
        Console.WriteLine($"Sinh vien diem cao nhat: {top.Name} ({top.Score})");
    }
}