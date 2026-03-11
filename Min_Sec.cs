public class Min_Sec
{
    public static void Min_Sec_Cal()
    {
        Console.WriteLine("Enter Seconds");
        int seconds=int.Parse(Console.ReadLine());
        Console.Write("Time: "+seconds/60+"Minuts"+seconds%60+"Seconds");
    }
}