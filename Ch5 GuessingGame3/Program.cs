using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

/*
 * Caleb Tomhave
 * Guessing Game 2
 * 9/20/25
 */
namespace Ch5_GuessingGame3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int min = 1;
            int max = 10;
            Random ranNumber = new Random();
            int randomNumber;
            randomNumber = ranNumber.Next(min, max);
            Boolean guessed = false;
            int userGuess;
            int upperGuess = max + 1;
            int lowerGuess = min - 1;
            int numGuesses = 0;
            while (!guessed)
            {
                Write("Input Guess: ({0}-{1}): ", min, max);
                userGuess = Convert.ToInt32(ReadLine());
                if (userGuess == randomNumber)
                {
                    WriteLine("Correct");
                    Write("Total Guesses: {0}", numGuesses + 1);

                    guessed = true;
                }
                else
                {
                    if (userGuess <= lowerGuess)
                    {
                        Write("Come on, you already know it's higher than {0}. ", lowerGuess);
                    }
                    else if (userGuess >= upperGuess)
                    {
                        Write("Come on, you already know it's lower than {0}. ", upperGuess);
                    }
                    else if (userGuess < randomNumber)
                    {
                        Write("It is more than {0}. ", userGuess);
                    }
                    else if (userGuess > randomNumber)
                    {
                        Write("It is less than {0}. ", userGuess);
                    }
                    if (userGuess < upperGuess && userGuess > randomNumber)
                    {
                        upperGuess = userGuess;
                    }
                    else if (userGuess > lowerGuess && userGuess < randomNumber)
                    {
                        lowerGuess = userGuess;
                    }
                    numGuesses++;
                }
            }
        }
    }
}
