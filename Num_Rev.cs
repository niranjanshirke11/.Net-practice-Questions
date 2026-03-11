public class Num_Rev
{
    public static void Num_Rev_()
    {
        Console.WriteLine("Enter Number");
        int num=int.Parse(Console.ReadLine());
        String numStr = num.ToString();

        String rev = "";

        for (int i = 0; i < numStr.Length; i++)
        {
            rev = rev + num % 10;
            num/=10;
        }

        Console.WriteLine("Reverse Number");
        Console.WriteLine(rev);
    }
}
