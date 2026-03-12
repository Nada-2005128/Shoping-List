using System;

class ShoppingList
{
    static void Main()
    {
        string[] items = new string[7];
        double[] prices = new double[7];
        int count = 0;

        Console.WriteLine("Welcome To Your Shopping List");

        while (count < 7)
        {
            Console.Write($"Enter item {count + 1}- ");
            items[count] = Console.ReadLine();

            Console.Write($"Enter the price for the {items[count]}: ");
            prices[count] = double.Parse(Console.ReadLine());

            count++;
        }

        Console.WriteLine("\nHere is Your Shopping List:");
        DisplayList(items, prices);

        double total = CalculateTotal(prices);
        Console.WriteLine($"\nYour Total Price is: {total}");

        Console.WriteLine(total > 100 ? "So expensive!" : "Safe");
    }

    static void DisplayList(string[] items, double[] prices)
    {
        for (int i = 0; i < items.Length; i++)
        {
            Console.WriteLine($"{i + 1}- {items[i]} -> ${prices[i]}");
        }
    }

    static double CalculateTotal(double[] prices)
    {
        double sum = 0;
        foreach (double price in prices)
        {
            sum += price;
        }
        return sum;
    }
}
