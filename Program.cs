using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        Console.Write("Nhap chuoi: ");
        string input = Console.ReadLine();
        Dictionary<char, int> counts = new Dictionary<char, int>();
        foreach (char c in input)
        {
            if (counts.ContainsKey(c)) counts[c]++;
            else counts[c] = 1;
        }
        foreach (var item in counts) Console.Write($"{item.Key}:{item.Value} ");
    }
}