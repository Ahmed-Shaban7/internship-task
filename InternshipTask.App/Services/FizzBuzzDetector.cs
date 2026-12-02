using System.Text;
using InternshipTask.App.Models;

namespace InternshipTask.App.Services;

/// <summary>
///logic of detecting the words to replace it.
/// </summary>
public class FizzBuzzDetector
{
    /// <summary>
    /// Minimum of input.
    /// </summary>
    public const int MinInputLength = 7;

    /// <summary>
    /// Maximum of input.
    /// </summary>
    public const int MaxInputLength = 100;

    /// <summary>
    /// replaces every 3rd word with Fizz, 5th with Buzz, and 15th with FizzBuzz while keeping symbols and spaces
    /// throws if input is null or length is not between 7 and 100
    /// </exception>
    public FizzBuzzResult GetOverlappings(string input)
    {
        ValidateInput(input);

        var resultBuilder = new StringBuilder(input.Length + 16);
        int wordIndex = 0; //alpha numaric words count
        int coincidenceCount = 0; //number of replaced words
        int i = 0; // pointer track the words in inputs

        while (i < input.Length)
        {
            if (IsWordCharacter(input[i], input, i))
            {
                int start = i;
                while (i < input.Length && IsWordCharacter(input[i], input, i))
                {
                    i++;
                }

                string word = input.Substring(start, i - start);
                wordIndex++;

                string replacement = GetReplacementWord(word, wordIndex, ref coincidenceCount);
                resultBuilder.Append(replacement);
            }
            else
            {
                resultBuilder.Append(input[i]);
                i++;
            }
        }

        return new FizzBuzzResult(resultBuilder.ToString(), coincidenceCount);
    }

    private static void ValidateInput(string input)
    {
        if (input is null)
        {
            throw new ArgumentNullException(nameof(input), "Input string cannot be null.");
        }

        if (input.Length < MinInputLength || input.Length > MaxInputLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(input),
                $"Input string length must be between {MinInputLength} and {MaxInputLength} characters. Actual length: {input.Length}.");
        }
    }

    private static bool IsWordCharacter(char current, string text, int index)
    {
        if (char.IsLetterOrDigit(current))
        {
            return true;
        }

        // Handle apostrophe
        if (current == '\'' &&
            index > 0 &&
            index + 1 < text.Length &&
            char.IsLetter(text[index - 1]) &&
            char.IsLetter(text[index + 1]))
        {
            return true;
        }

        return false;
    }

    private static string GetReplacementWord(string originalWord, int wordPosition, ref int count)
    {
        bool isMultipleOfThree = wordPosition % 3 == 0;
        bool isMultipleOfFive = wordPosition % 5 == 0;

        if (isMultipleOfThree && isMultipleOfFive)
        {
            count++;
            return "FizzBuzz";
        }

        if (isMultipleOfThree)
        {
            count++;
            return "Fizz";
        }

        if (isMultipleOfFive)
        {
            count++;
            return "Buzz";
        }

        return originalWord;
    }
}