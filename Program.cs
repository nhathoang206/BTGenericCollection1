using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
        var distinctList = numbers.Distinct().ToList();
        Console.WriteLine("Danh sach khong trung lap:");
        distinctList.ForEach(n => Console.Write(n + " "));
    }
}