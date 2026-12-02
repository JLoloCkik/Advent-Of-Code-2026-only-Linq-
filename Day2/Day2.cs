public class Day2 {
    public static void Main() {
        string palya = string.Concat(Enumerable.Repeat("roygbv", 10000));
        string input = "r" + "bbvrgrbgogrbvrbgbrrbgogbvgbvrgvgbvrgovboggrovvvgvrgvrvogrrrbvgrbrggbbvbrgbgvvrrogvvobvgggrbogvvvbororobvgggbgbgrogvrgvvggbbvvbrggbgvgvggbovgbrrvrgrgggrgbrgbgbgobvbvvbbbbgbvgvrrrgrgrgrbggobbgbgvbvgrbgbrbvrovvvvbroobgvbbogovgroogbvgrvrgggvrroobgvbbgvorgvgogbobgobvvgoggrbrgbrgbgbbgogbvgrobbbvgvvgvrgbrbgbgvggrrbrovgggbrbvrgborrggvbbvbgbvrgvbvrbgggbrovgbobbvgrvbboggrrrbbrborovogvrrbororgvbrbobgovbbbvrbogvbogvgvbrorbbrbbggrogggbrgobbrggoogrogvrbvvrgvgvgggbvovobrvggvggbrbggrvboorbborbbggbrgggvgvgbogbbrogvbrggvrogrvvgvgbbvovgrgbgbgvvgvrvrbbrggbgvbbvbbbrbvborrbvvrgbrorbvvrvggboogbrvorbbovbgrrggbrvogvgvggbvbvgorggggrvrvvogbvorgvgbgggvggrgovbvgrvboovgovbbgorgovgbgoboggrvvvbgbvvvvvbbogvrbrvogrbrgvggrrrgbvgbbgrgbbggbrbgvrbgorbvbvgvgbbobrbbbobgvvvogvvvrbrgvvbgbbgogrgrgggvrrogbrbrrrbrrgbvrvbvrvovbvgbbbbgggggvbgbvgrgbbvbvgrgvrovvgvrggvvgvboborbrbobgbrbggbvrvgogbbgggvbvbvbbbrggbggvbrvbgrrbvgvgbgoogbgrrgrgrvrrvgrbbbggvvbbobobvvoobrrvvvvbrbbogrvoobogbgorvbgrbgbvbgvvvobrbbgvgborrobrrgbbrogvorggborbrgvogvrobv";

        var waypoints = palya.ToList();
        var A = input
            .Select(x => {
                int idx = waypoints.IndexOf(x);
                waypoints = waypoints.Skip(idx + 1).ToList();
                return idx + 1;
            })
            .ToArray().Sum() - 1;

        waypoints = palya.ToList();

        var B = Enumerable.Repeat(
                input
                    .Skip(1)
                    .GroupBy(x => x)
                    .ToDictionary(g => g.Key, g => g.Count()),
                input.Length - 1
            )
            .Select(dict => {
                char best = dict
                    .Where(kv => kv.Value > 0)
                    .MaxBy(kv => waypoints.IndexOf(kv.Key)).Key;
                
                dict[best]--;

                int idx = waypoints.IndexOf(best);
                waypoints = waypoints.Skip(idx + 1).ToList();
                return idx + 1;
            })
            .Sum();

        Console.WriteLine(A);
        Console.WriteLine(B); 
    }
}