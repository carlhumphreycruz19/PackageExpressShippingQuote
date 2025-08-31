using System;

class Program
{
    static void Main()
    {
        // Display the welcome message
        Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

        // Prompt user to enter the package weight
        Console.WriteLine("Please enter the package weight:");
        float weight = float.Parse(Console.ReadLine());  // Convert the user input to float

        // Check if weight exceeds 50
        if (weight > 50)
        {
            // If so, show error and end program
            Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
            return;
        }

        // Prompt for package width
        Console.WriteLine("Please enter the package width:");
        float width = float.Parse(Console.ReadLine());  // Convert user input to float

        // Prompt for package height
        Console.WriteLine("Please enter the package height:");
        float height = float.Parse(Console.ReadLine());  // Convert user input to float

        // Prompt for package length
        Console.WriteLine("Please enter the package length:");
        float length = float.Parse(Console.ReadLine());  // Convert user input to float

        // Calculate total dimensions
        float dimensionTotal = width + height + length;

        // Check if dimensions exceed 50
        if (dimensionTotal > 50)
        {
            // If so, show error and end program
            Console.WriteLine("Package too big to be shipped via Package Express.");
            return;
        }

        // Calculate quote: (width * height * length * weight) / 100
        float quote = (width * height * length * weight) / 100;

        // Display the quote as a dollar amount with two decimal places
        Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2"));

        // Thank the user
        Console.WriteLine("Thank you!");
    }
}
