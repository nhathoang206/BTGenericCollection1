using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<int> numbers = new List<int> { 10, 20, 30, 40, 50 };
        Console.WriteLine("Danh sach cac phan tu:");
        foreach (int n in numbers) Console.Write(n + " ");
    }
}