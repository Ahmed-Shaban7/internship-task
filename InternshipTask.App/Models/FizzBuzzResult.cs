namespace InternshipTask.App.Models;

/// <summary>
/// Represents the result in class to return the words and the count .
/// </summary>
public class FizzBuzzResult
{
    /// <summary>
    /// represent the final result after replacments .
    /// </summary>
    public string OutputString { get; }

    /// <summary>
    /// Gets the total count.
    /// </summary>
    public int Count { get; }

    // sets the output text and how many words got replaced in Ctor
    public FizzBuzzResult(string outputString, int count)
    {
        OutputString = outputString;
        Count = count;
    }
}