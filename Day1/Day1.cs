using System.Globalization;

public class Day1 {
    public static void Main() {
        List<int> data = File
            .ReadAllLines("../../../data.txt")
            .Select(int.Parse).ToList();

        var A = data
            .GroupBy(x => x)
            .Select(x => new {
                Key = x.Key,
                value = x.Count()
            }).OrderByDescending(x => x.value)
            .Take(3)
            .Aggregate(1,(acc, f)=> acc * f.Key); 
        
        var B = data
            .GroupBy(x => x)
            .Select(x => new {
                Key = x.Key,
                value = x.Count()
            }).OrderBy(x => x.value)
            .Take(3)
            .Aggregate(1,(acc, f)=> acc * f.Key); 
        
            Console.WriteLine(A);
            Console.WriteLine(B);
    }
}