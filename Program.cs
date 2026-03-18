using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<string> students = new List<string> { "An", "Binh", "Chi" };
        Console.Write("Nhap ten can xoa: ");
        string name = Console.ReadLine();
        if (students.Remove(name)) Console.WriteLine("Da xoa thanh cong.");
        else Console.WriteLine("Khong tim thay ten.");
    }
}