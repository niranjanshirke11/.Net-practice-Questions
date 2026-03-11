public class Price
{
    public static void Pricing()
    {
        Console.WriteLine("Wnter ITems buy");
        int items=int.Parse(Console.ReadLine());

        if (items <= 10)
        {
            Console.WriteLine($"Total Price {items}  is {items * 120}");
        }
        else if(items > 10 && items <= 99)
        {
            Console.WriteLine($"Total Price {items}  is {items * 100}");
        }
        else if(items>100)
        {
            Console.WriteLine($"Total Price {items}  is {items * 70}");
        }   
    }
}