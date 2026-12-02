using InternshipTask.App.Services;

namespace InternshipTask.App;


internal class Program
{
    private static void Main(string[] args)
    {
        var detector = new FizzBuzzDetector();

        string sampleText =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        Console.WriteLine("Input");
        Console.WriteLine(sampleText);

        var result = detector.GetOverlappings(sampleText);

        Console.WriteLine("\n Result");
        Console.WriteLine("output string:");
        Console.WriteLine(result.OutputString);
        Console.WriteLine($"\ncount: {result.Count}");
    }
}