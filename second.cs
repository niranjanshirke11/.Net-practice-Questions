public class Second
{
    public static void DigitSum()
    {
        Console.WriteLine("Sum of All Digits");
        int num = int.Parse(Console.ReadLine());

        int sum = 0;


        while (num > 0)
        {
            sum = sum + (num % 10);
            num=num/10;


        }

        Console.WriteLine(sum);


    }
}

