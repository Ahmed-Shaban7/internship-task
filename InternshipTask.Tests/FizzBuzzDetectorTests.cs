using InternshipTask.App.Services;

namespace InternshipTask.Tests;

// tests for FizzBuzzDetector validation and replacement logic
public class FizzBuzzDetectorTests
{
    private readonly FizzBuzzDetector _detector = new();

    // checks null input throws exception
    [Fact]
    public void GetOverlappings_NullInput_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _detector.GetOverlappings(null!));
    }

    // checks strings shorter than 7 chars throw exception
    [Theory]
    [InlineData("")]
    [InlineData("short")]
    [InlineData("123456")]
    public void GetOverlappings_InputShorterThanSevenCharacters_ThrowsArgumentOutOfRangeException(string input)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
    }

    // checks strings longer than 100 chars throw exception
    [Fact]
    public void GetOverlappings_InputLongerThanHundredCharacters_ThrowsArgumentOutOfRangeException()
    {
        string input = new string('a', 101);

        Assert.Throws<ArgumentOutOfRangeException>(() => _detector.GetOverlappings(input));
    }

    // checks exact lengths 7 and 100 work fine
    [Fact]
    public void GetOverlappings_BoundaryLengthsSevenAndHundred_Succeeds()
    {
        string sevenChars = "one two"; // length 7
        string hundredChars = new string('a', 100); // length 100

        var resultSeven = _detector.GetOverlappings(sevenChars);
        var resultHundred = _detector.GetOverlappings(hundredChars);

        Assert.Equal("one two", resultSeven.OutputString);
        Assert.Equal(0, resultSeven.Count);
        Assert.Equal(hundredChars, resultHundred.OutputString);
        Assert.Equal(0, resultHundred.Count);
    }

    // tests the task example that exist in documetation
    [Fact]
    public void GetOverlappings_MaryHadALittleLambExample_ReturnsExpectedOutputAndCount()
    {
        string input =
            "Mary had a little lamb\n" +
            "Little lamb, little lamb\n" +
            "Mary had a little lamb\n" +
            "It's fleece was white as snow";

        string expectedOutput =
            "Mary had Fizz little Buzz\n" +
            "Fizz lamb, little Fizz\n" +
            "Buzz had Fizz little lamb\n" +
            "FizzBuzz fleece was Fizz as Buzz";

        var result = _detector.GetOverlappings(input);

        Assert.Equal(expectedOutput, result.OutputString);
        Assert.Equal(9, result.Count);
    }

    // keeps symbols and extra spaces while replacing words
    [Fact]
    public void GetOverlappings_SymbolsAndMultipleSpaces_PreservesNonAlphanumericCharacters()
    {
        string input = "one,  two!! three... four? five; six789";

        var result = _detector.GetOverlappings(input);

        Assert.Equal("one,  two!! Fizz... four? Buzz; Fizz", result.OutputString);
        Assert.Equal(3, result.Count);
    }

    // no words means no replacements and count 0
    [Fact]
    public void GetOverlappings_OnlySymbolsAndSpaces_ReturnsUnchangedWithZeroCount()
    {
        string input = "!@#$%^&*()   ---   ...";

        var result = _detector.GetOverlappings(input);

        Assert.Equal(input, result.OutputString);
        Assert.Equal(0, result.Count);
    }

    // checks 15th word becomes FizzBuzz and counts as 1
    [Fact]
    public void GetOverlappings_FifteenWords_CountsFizzBuzzAsOneCoincidence()
    {
        string input = "w1 w2 w3 w4 w5 w6 w7 w8 w9 w10 w11 w12 w13 w14 w15";

        var result = _detector.GetOverlappings(input);

        Assert.Equal("w1 w2 Fizz w4 Buzz Fizz w7 w8 Fizz Buzz w11 Fizz w13 w14 FizzBuzz", result.OutputString);
        
        Assert.Equal(7, result.Count);
    }
}