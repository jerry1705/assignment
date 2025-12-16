namespace Assignment1;

class Program
{

    public static List<string> GetUniqueFruits(List<string> list1, List<string> list2)
    {
        var combinedList = list1.Concat(list2);

        List<string> result = combinedList
            .GroupBy(fruit => fruit)
            .Where(group => group.Count() == 1)
            .Select(group => group.Key)
            .ToList();

        return result;
    }

    static void Main(string[] args)
    {
         List<string> list1 = new List<string>
        {
            "mango", "banana", "orange", "banana"
        };

        List<string> list2 = new List<string>
        {
            "apple", "mango", "watermelon"
        };

        var result = GetUniqueFruits(list1, list2);

        Console.WriteLine("Output:");
        foreach (var fruit in result)
        {
            Console.WriteLine(fruit);
        }
    }
}
