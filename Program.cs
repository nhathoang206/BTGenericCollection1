using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<string> list = new List<string> { "Apple", "Banana", "Orange" };
        Console.Write("Nhap chuoi can kiem tra: ");
        string search = Console.ReadLine();
        Console.WriteLine(list.Contains(search) ? "Ton tai." : "Khong ton tai.");
    }
}