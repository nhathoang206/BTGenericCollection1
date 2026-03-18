using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<int> list = new List<int> { 1, 2, 3, 4, 5 };
        list.Reverse();
        Console.WriteLine("Danh sach sau khi dao nguoc:");
        list.ForEach(n => Console.Write(n + " "));
    }
}