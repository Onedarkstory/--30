using System;

class Program
{
    static void Main()
    {
        int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.WriteLine("Исходный массив:");
        PrintArray(numbers);

        Shuffle(numbers);

        Console.WriteLine("Перемешанный массив:");
        PrintArray(numbers);
    }

    static void Shuffle(int[] array)
    {
        Random random = new Random();

        for (int i = array.Length - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);

            int temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }
    static void PrintArray(int[] array)
    {
        Console.WriteLine(string.Join(", ", array));
    }
}