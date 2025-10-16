using CalculatorApp;

Console.WriteLine("=== Calculator App ===");
Console.WriteLine();

var calculator = new Calculator();
bool continueCalculating = true;

while (continueCalculating)
{
    try
    {
        Console.WriteLine("Select an operation:");
        Console.WriteLine("1. Add");
        Console.WriteLine("2. Subtract");
        Console.WriteLine("3. Multiply");
        Console.WriteLine("4. Divide");
        Console.WriteLine("5. Exit");
        Console.Write("Enter your choice (1-5): ");
        
        string? choice = Console.ReadLine();
        
        if (choice == "5")
        {
            continueCalculating = false;
            Console.WriteLine("Thank you for using Calculator App!");
            break;
        }
        
        Console.Write("Enter first number: ");
        if (!double.TryParse(Console.ReadLine(), out double num1))
        {
            Console.WriteLine("Invalid number. Please try again.");
            Console.WriteLine();
            continue;
        }
        
        Console.Write("Enter second number: ");
        if (!double.TryParse(Console.ReadLine(), out double num2))
        {
            Console.WriteLine("Invalid number. Please try again.");
            Console.WriteLine();
            continue;
        }
        
        double result = choice switch
        {
            "1" => calculator.Add(num1, num2),
            "2" => calculator.Subtract(num1, num2),
            "3" => calculator.Multiply(num1, num2),
            "4" => calculator.Divide(num1, num2),
            _ => throw new InvalidOperationException("Invalid choice.")
        };
        
        Console.WriteLine($"Result: {result}");
        Console.WriteLine();
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
        Console.WriteLine();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
        Console.WriteLine();
    }
}
