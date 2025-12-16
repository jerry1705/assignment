namespace Question4;

class Program
{
    static string FindGreater(int A, int B)
    {
        string[] result = 
        {
            "B is greater",
            "Both are equal",
            "A is greater"
           
        };

        return result[Math.Sign(A - B) + 1];
    }

    static void Main()
    {
        int A = 102;
        int B = 92;

        Console.WriteLine(FindGreater(A, B));
    }
}
