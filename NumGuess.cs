using System;
using System.Security.Cryptography.X509Certificates;

namespace NumGuess
{
    public static class Common
    {
        public static void PrintBanner()
        {
            Console.Write("Welcome to the Number Guessing Game!\r\nI'm thinking of a number between 1 and 100.\r\nYou have 5 chances to guess the correct number.");
        }
        public static void PrintGame()
        {
            Console.Write("Please select the difficulty level:\r\n1. Easy (10 chances)\r\n2. Medium (5 chances)\r\n3. Hard (3 chances)");
        }
        public static void N_Line()
        {
            Console.WriteLine("\n");
        }
        public static void Input_Handler(string _Difficulty_input)
        {
            if (Array.Exists(_Difficulty, element => element == _Difficulty_input))
            {
                Console.WriteLine("Great! Starting the game...");
            }
            else
            {
                Console.WriteLine("Invalid choice. Please pick 1, 2, or 3.");
            }
        }
        public static string[] _Difficulty = { "1", "2", "3"}; 
        public enum Difficulty
        {
            EASY,
            MED,
            HARD
        }
    }

    public class GameRuntime()
    {
        public static void Get_Input()
        {
            var _Diff_input = Console.ReadLine();
        }
    }

    public class Program{
        public static void Main(string[] args)
        {
            Common.PrintBanner();
            Common.N_Line();
            Common.PrintGame();
        }
    }
}