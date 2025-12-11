using System;

class Program
{
    static void Main()
    {
        Console.Write("How many numbers do you want in the array? ");
        int size = int.Parse(Console.ReadLine());

        int[] numbers = new int[size];

        Console.WriteLine("Enter the numbers:");
        for (int i = 0; i < size; i++)
        {
            Console.Write("Number " + (i + 1) + ": ");
            numbers[i] = int.Parse(Console.ReadLine());
        }

        Console.Write("What number do you want to find? ");
        int search = int.Parse(Console.ReadLine());

        int position = -1;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] == search)
            {
                position = i;
                break;
            }
        }

        if (position != -1)
        {
            Console.WriteLine("Found " + search + " at position " + position);
        }
        else
        {
            Console.WriteLine(search + " is not in the array");
        }
    }
}
