namespace NumberGuesser_Game;

public class NumberGuesser
{
    private int number;
    private int min;
    private int max;
    private int guesses;
    private readonly Random random;

    /// <summary>
    /// Initializes a new instance of the NumberGuesser class with a specified range.
    /// </summary>
    /// <param name="min">The minimum value for the random number.</param>
    /// <param name="max">The maximum value for the random number.</param>
    public NumberGuesser(int min, int max)
    {
        this.min = min;
        this.max = max;
        random = new Random();
        number = random.Next(this.min, this.max + 1);
        guesses = 0;
    }

    public void Play()
    {
        int guess;
        do
        {
            Console.Write("Enter a guessed number between {0} and {1}: ", min, max);

            if (!tryGetValidGuess(out guess))
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
                Console.WriteLine();
                continue;
            }

            guesses++;
            evaluateGuess(guess);
            Console.WriteLine();
        }
        while (guess != number);
    }

    private bool tryGetValidGuess(out int guess)
    {
        try
        {
            string? input = Console.ReadLine();
            return int.TryParse(input, out guess);
        }
        catch
        {
            guess = 0;
            return false;
        }
    }

    private void evaluateGuess(int guess)
    {
        if (guess == number)
        {
            Console.WriteLine("CORRECT! The number you were looking for is " + number);
            Console.WriteLine("You needed {0} attempts.", guesses);
        }
        else if (guess > number)
        {
            Console.WriteLine("The number is smaller than " + guess);
        }
        else if (guess < number)
        {
            Console.WriteLine("The number is larger than " + guess);
        }
    }
}
