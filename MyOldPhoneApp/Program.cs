using System;
using System.Text; 
using System.Collections.Generic; 

namespace MyOldPhoneApp
{
    // Declare class
    public class OldPhonePadConverter
    {
        private static readonly Dictionary<char, string> KeyMapping = new Dictionary<char, string>
        {
            { '1', "&'(" }, // Standard mapping
            { '2', "ABC" },
            { '3', "DEF" },
            { '4', "GHI" },
            { '5', "JKL" },
            { '6', "MNO" },
            { '7', "PQRS" },
            { '8', "TUV" },
            { '9', "WXYZ" },
            { '0', " " }     // space
        };

        // Helper function to decode a sequence like "555" into 'L'
        // currentResultText is pass to check parentheses
        private static char DecodeSequence(string sequence, string currentResultText)
        {
            // check for parentheses ( ) condition
            if (sequence == "111")
            {
                // Count open and closed parentheses in the text so far
                int openParenthesesCount = 0;
                int closeParenthesesCount = 0;
                foreach (char ch in currentResultText)
                {
                    if (ch == '(') openParenthesesCount++;
                    if (ch == ')') closeParenthesesCount++;
                }

                // If there's an unclosed '(', type a ')'
                if (openParenthesesCount > closeParenthesesCount)
                {
                    return ')';
                }
                else
                {
                    return '('; // Otherwise, type an '('
                }
            }

            if (string.IsNullOrEmpty(sequence))
            {
                return '\0'; // Return a null character if empty
            }

            // Get the mapping (e.g., '5' -> "JKL")
            char key = sequence[0];
            if (!KeyMapping.ContainsKey(key))
            {
                return '\0'; // return null for invalid key
            }

            string letters = KeyMapping[key];
            
            // "5" (length 1) -> index (1-1) % 3 = 0 -> 'J'
            // "555" (length 3) -> index (3-1) % 3 = 2 -> 'L'
            // "5555" (length 4) -> index (4-1) % 3 = 0 -> 'J'
            int index = (sequence.Length - 1) % letters.Length;
            
            return letters[index];
        }

        public static string OldPhonePad(string input)
        {
            if (input == null)
            {
                throw new ArgumentNullException(nameof(input), "Input cannot be null");
            }
            
            var result = new StringBuilder();
            var currentSequence = new StringBuilder();
            bool sendPressed = false;

            foreach (char c in input)
            {
                // Case 1: Send button
                if (c == '#')
                {
                    // Commit whatever is left and stop
                    char letter = DecodeSequence(currentSequence.ToString(), result.ToString());
                    if (letter != '\0')
                    {
                        result.Append(letter);
                    }
                    sendPressed = true;
                    break; // Exit the loop
                }

                // Case 2: Backspace button 
                if (c == '*')
                {
                    
                    if (currentSequence.Length > 0)
                    {
                        currentSequence.Clear();
                    }
                    // if there is no in-progress sequence,
                    // delete the last committed character from the result.
                    else if (result.Length > 0)
                    {
                        result.Length--; // remove last char
                    }
                    continue;
                }
                

                // Case 3: Space (pause button)
                if (c == ' ')
                {
                    // Commit the current sequence and reset
                    char letter = DecodeSequence(currentSequence.ToString(), result.ToString());
                    if (letter != '\0')
                    {
                        result.Append(letter);
                    }
                    currentSequence.Clear();
                    continue;
                }

                // Case 4: For digit
                if (KeyMapping.ContainsKey(c))
                {
                    // If the sequence is empty OR the same digit which already tracking
                    if (currentSequence.Length == 0 || c == currentSequence[0])
                    {
                        currentSequence.Append(c);
                    }
                    else
                    {
                        char letter = DecodeSequence(currentSequence.ToString(), result.ToString());
                        if (letter != '\0')
                        {
                            result.Append(letter);
                        }
                        
                        // Start new sequence
                        currentSequence.Clear();
                        currentSequence.Append(c);
                    }
                }

                // Other characters are ignored
            }

            return sendPressed ? result.ToString() : "";
        }
    }

    public class Program
    {


        public static void Main(string[] args)
        {
            Console.WriteLine("--- Old Phone Pad Simulator ---");
            Console.WriteLine("Enter your key presses (e.g., 4433555 555666#)");
            Console.WriteLine("Type 'exit' or press Enter to quit.");

            // Loop until the user types 'exit' or Press Enter
            while (true)
            {
                // Get input from the user
                Console.Write("\nInput:  ");
                string userInput = Console.ReadLine() ?? string.Empty;

                // Check for exit condition
                if (string.IsNullOrEmpty(userInput) || userInput == "exit")
                {
                    break;
                }

                // Call function
                string output = OldPhonePadConverter.OldPhonePad(userInput);

                // Reply the output
                Console.WriteLine($"Output: {output}");
            }

            Console.WriteLine("Goodbye!");
        }
            
    }
}