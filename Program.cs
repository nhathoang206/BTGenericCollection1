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
        List<Student> students = new List<Student> { new Student(), new Student() };
        Console.WriteLine($"Tong so sinh vien: {students.Count}");
    }
}