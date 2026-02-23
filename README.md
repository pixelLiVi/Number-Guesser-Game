# Number Guesser Game

A simple console-based number guessing game written in C#.

## Description

The game generates a random number within a specified range and challenges the player to guess it. After each guess, the game provides feedback indicating whether the target number is higher or lower. The game counts your attempts and displays the total at the end.

## Requirements

- .NET 10 or higher
- C# 14.0 or higher

## How to Play

1. Run the application
2. Enter a number within the specified range
3. Get feedback on whether your guess is too high or too low
4. Continue guessing until you find the correct number
5. View your total number of attempts

## Usage

```csharp
var game = new NumberGuesser(1, 100);
game.Play();
```

## License

This project is open source and available on GitHub at [pixelLiVi/Number-Guesser-Game](https://github.com/pixelLiVi/Number-Guesser-Game)