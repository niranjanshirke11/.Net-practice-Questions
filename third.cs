public class Third
{
    public static void Palindrome()
    {
        Console.WriteLine("check Palindrome without Recursion");

        String word = Console.ReadLine();
        word = word.ToLower();
        

        String rev = "";

        for (int i = 0; i < word.Length; i++)
        {
            rev = word[i] + rev;
        }
        Console.Write(rev);

        if (rev == word)
        {
            Console.WriteLine("Word Is Plindrome");
        }
        else
        {
            Console.WriteLine("Word Is Not Plindrome");
        }


        Console.WriteLine("check Palindrome with Recursion");

        String word1 = Console.ReadLine();
        word1 = word1.ToLower();

        String check_pal = RecursivePal(word1);

        if(check_pal == word1)
        {
            Console.WriteLine("Word Is Plindrome");
            Console.ReadLine();
        }
        else
        {
            Console.WriteLine("Word Is Not Plindrome");
            Console.ReadLine();
        }

    }

    public static String RecursivePal(String word)
    {
        if (word.Length == 0)
        {
            return word;
        }
        else
        {
             return RecursivePal(word.Substring(1)) + word[0];
     
        }
    }
}
