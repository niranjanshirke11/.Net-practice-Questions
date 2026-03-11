public class Fourth
{
    public static void SquareRoot()
    {
        Console.WriteLine("Find Root");

        int num = int.Parse(Console.ReadLine());

        if (num < 0)
        {
            Console.WriteLine("Num Cannot be Negative");
        }
        else
        {
            double root=Math.Sqrt(num);
            Console.WriteLine(root);
        }
    }
}