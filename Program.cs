using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<int> numbers = new List<int> { 9, 1, 5, 3, 7 };
        numbers.Sort();
        Console.WriteLine("Danh sach sau khi sap xep:");
        numbers.ForEach(n => Console.Write(n + " "));
    }
}