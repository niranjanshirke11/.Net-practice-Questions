public class Omit
{
    public static void Omit_char()
    {
        Console.WriteLine("Enter String");  
        String str1 = Console.ReadLine();

        Console.WriteLine("Enter String2");
        String str2 = Console.ReadLine();

        String Combine = str1 + str2;
        Console.WriteLine(Combine);
        String res = "" + Combine[0];

        for (int i = 1; i < Combine.Length; i++)
        {
            if (Combine[i] != Combine[i - 1])
            {
                res+=Combine[i];
            }
        }

        Console.WriteLine(res);
    }
}
