public class String_mal
{
    public static void String_mal_last_3()
    {
        String str= Console.ReadLine();
        Console.WriteLine(str.Substring(0,str.Length-3)+(str.Substring(str.Length-3,str.Length-1).ToUpper()));
    }
}