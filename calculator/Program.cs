bool continueCalculating = true;

while (continueCalculating)
{
    Console.WriteLine();
    Console.WriteLine("=== Calculator ===");

    Console.Write("Enter first number: ");

    if (!double.TryParse(Console.ReadLine(), out double firstNumber))
    {
        Console.WriteLine("Invalid first number.");
        continue;
    }

    Console.Write("Enter second number: ");

    if (!double.TryParse(Console.ReadLine(), out double secondNumber))
    {
        Console.WriteLine("Invalid second number.");
        continue;
    }

    Console.Write("Enter operation (+, -, *, /): ");
    string? operation = Console.ReadLine();

    double result;

    switch (operation)
    {
        case "+":
            result = firstNumber + secondNumber;
            break;

        case "-":
            result = firstNumber - secondNumber;
            break;

        case "*":
            result = firstNumber * secondNumber;
            break;

        case "/":

            if (secondNumber == 0)
            {
                Console.WriteLine("Cannot divide by zero.");
                continue;
            }

            result = firstNumber / secondNumber;
            break;

        default:
            Console.WriteLine("Invalid operation.");
            continue;
    }

    Console.WriteLine($"Result: {result}");

    Console.WriteLine();
    Console.Write("Do you want to perform another calculation? (y/n): ");

    string? answer = Console.ReadLine();

    if (answer?.ToLower() != "y")
    {
        continueCalculating = false;
    }
}

Console.WriteLine();
Console.WriteLine("Thank you for using the calculator!");