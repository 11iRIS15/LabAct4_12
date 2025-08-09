using System;
using System.Collections.Generic;

class Activity12
{
    static void Main()
    {
        List<string> products = new List<string>();
        List<int> stocks = new List<int>();

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Enter product name #{i + 1}: ");
            products.Add(Console.ReadLine());

            Console.Write($"Enter stock for {products[i]}: ");
            int stock = int.Parse(Console.ReadLine());

            if (stock < 10)
            {
                stock += 20;
                Console.WriteLine($"{products[i]} restocked by 20.");
            }

            stocks.Add(stock);
        }

        Console.WriteLine("\nFinal Stock Levels:");
        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine($"{products[i]} - {stocks[i]}");
        }
    }
}

