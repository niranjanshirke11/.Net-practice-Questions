public class Array_present
{
    public static void Arr_Present()
    {
        int []Arr = { 1, 2, 3, 4, 5, 6};

        Console.WriteLine("Enter the number to check in array");
        int num = int.Parse(Console.ReadLine());    

        for (int i = 0; i < Arr.Length; i++)
        {
            if (num == Arr[i])
            {
                Console.WriteLine("Present");
                break;
            }
        }
    } 
}