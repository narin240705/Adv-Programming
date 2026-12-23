using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // 1) รับข้อมูลและแยก
        Console.WriteLine("====================================");
        Console.WriteLine(" SALES SUMMARY PROGRAM");
        Console.WriteLine("====================================");

        Console.Write("Enter sales: ");
        string input = Console.ReadLine() ?? "";
        string[] parts = input.Split(',');

        // 2) ตรวจสอบและเก็บลง List
        List<decimal> sales = new List<decimal>();
        int invalidCount = 0;

        foreach (string part in parts)
        {
            string text = part.Trim();

            if (decimal.TryParse(text, out decimal amount) && amount > 0)
            {
                sales.Add(amount);
            }
            else
            {
                Console.WriteLine($"Invalid data: {text}");
                invalidCount++;
            }
        }

        if (sales.Count == 0)
        {
            Console.WriteLine("No valid sales records.");
            Console.WriteLine("====================================");
            return;
        }

        // 3) คำนวณ
        decimal total = 0;
        decimal max = sales[0];
        decimal min = sales[0];

        foreach (decimal s in sales)
        {
            total += s;
            if (s > max) max = s;
            if (s < min) min = s;
        }

        decimal average = total / sales.Count;

        Console.WriteLine("------------ SALES SUMMARY ---------");
        Console.WriteLine($"Valid records : {sales.Count}");
        Console.WriteLine($"Invalid records : {invalidCount}");
        Console.WriteLine($"Total sales : {total:F2}");
        Console.WriteLine($"Average sales : {average:F2}");
        Console.WriteLine($"Maximum sales : {max:F2}");
        Console.WriteLine($"Minimum sales : {min:F2}");

        // 4) เรียงจากมากไปน้อย
        decimal[] original = sales.ToArray();
        decimal[] sorted = sales.ToArray();
        Array.Sort(sorted);
        Array.Reverse(sorted);

        Console.WriteLine("Original sales:");
        PrintSales(original);
        Console.WriteLine("Sorted sales (Descending):");
        PrintSales(sorted);
        Console.Write("Enter amount to search: ");
        string searchText = Console.ReadLine() ?? "";

        if (decimal.TryParse(searchText.Trim(), out decimal target))
        {
            int found = 0;
            foreach (decimal s in sales)
            {
                if (s == target) found++;
            }
            Console.WriteLine($"Found: {found} record(s)");
        }
        else
        {
            Console.WriteLine("Invalid search amount.");
        }
        Console.WriteLine("====================================");
    }

    static void PrintSales(decimal[] values)
    {
        for (int i = 0; i < values.Length; i++)
        {
            if (i > 0) Console.Write(", ");
            Console.Write(values[i].ToString("F2"));
        }
        Console.WriteLine();
    }
}