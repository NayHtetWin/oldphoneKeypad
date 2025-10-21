# Old Phone Keypad Simulator

This application simulates an old T9-style phone keypad. It converts a string of numeric key presses, including pauses and backspaces, into the corresponding text message.

## Program Description

The application maps numeric inputs to letters. Repeated presses of the same key cycle through the assigned letters.

**Key Mappings:**

  * `'1'` -> `"&'("`
  * `'2'` -> `"ABC"`
  * `'3'` -> `"DEF"`
  * `'4'` -> `"GHI"`
  * `'5'` -> `"JKL"`
  * `'6'` -> `"MNO"`
  * `'7'` -> `"PQRS"`
  * `'8'` -> `"TUV"`
  * `'9'` -> `"WXYZ"`
  * `'0'` -> `" "` (Space)

**Special Characters:**
  * **`111` (Parentheses):** "If an open parenthesis (`(`) exists without a matching close parenthesis (`)`), it types (`(`) otherwise, it types (`)`).
  * **`#` (Send):** Finalizes the message and terminates input processing.
  * **`*` (Backspace):** Deletes the last character in the current sequence. If the current sequence is empty, it deletes the last character from the final output.
  * **`     ` (Space):** A space in the input string acts as a pause, committing the previous letter. This allows you to type letters from different keys consecutively.

## How to Run

1.  Navigate to the project's folder in your terminal.
2.  Run the application using the `dotnet run` command:
    ```bash
    cd MyOldPhoneApp
    dotnet run
    ```
3.  The program will prompt you for input. Type your key sequence and press Enter.

**Examples:**

  * **Input:** `33#` **Output:** `E`
  * **Input:** `227*#` **Output:** `B`
  * **Input:** `4433555 555666#` **Output:** `HELLO`
  * **Input:** `8 88777444666*664#` **Output:** `TURING`

## Running Tests

To run the associated unit tests for the project, use the following command at root folder:

```bash
dotnet test
```

## Code Overview

The program's logic is contained within the `OldPhonePadConverter` class.

### `public static string OldPhonePad(string input)`

This is the main public method. It iterates through the input string character by character, managing the state (the `currentSequence` being typed and the final `result`). It handles the logic for committing letters, backspacing, or pausing.

### `private static char DecodeSequence(string sequence)`

This private helper function decodes a sequence of identical digits (e.g., `"555"`) into its corresponding character (`'L'`). It uses the modulo operator (`%`) to handle wrap-around (e.g., pressing `2` four times results in `'A'`).