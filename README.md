## What I Did
- Organized the project cleanly by separating the result model (`FizzBuzzResult`) from the main detection and validation logic (`FizzBuzzDetector`).
- Added input validation to make sure the string is not `null` and its length is between `7` and `100` characters.
- Wrote the word parsing manually without external libraries, counting each replacement (`Fizz`, `Buzz`, or `FizzBuzz`) as `1`.
- Added comments and xUnit unit tests to cover the main cases and validation rules.