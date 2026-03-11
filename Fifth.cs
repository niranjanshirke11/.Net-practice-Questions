public class Fifth
{
    public static void Factorial()
    {
        Console.WriteLine("Factorial");
        int num=int.Parse(Console.ReadLine());

        int FactCheck = Fact_Check(num);
        Console.WriteLine($"Factorial of {num} is {FactCheck}");   
    }

    public static int Fact_Check(int num)
    {
        if(num==0 || num == 1)
        {
            return 1;
        }
        else
        {
            return num * Fact_Check(num - 1);
        }
    }
}