using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Tran Nhat Hoang - MSV: 2415053122115 - Lop: 225LTC#01\n");
        Dictionary<string, string> dict = new Dictionary<string, string> {
            {"hello", "xin chao"}, {"book", "quyen sach"}
        };
        Console.Write("Nhap tu tieng Anh: ");
        string word = Console.ReadLine().ToLower();
        Console.WriteLine(dict.ContainsKey(word) ? $"Nghia la: {dict[word]}" : "Khong tim thay.");
    }
}