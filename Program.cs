// Will need to create a nested loop using user input

// Ask user for desired number and ask for width
Console.Write("Enter a number: ");
int number = Convert.ToInt32(Console.ReadLine());

Console.Write("Enter the desired width: ");
int width = Convert.ToInt32(Console.ReadLine());

// Create outer loop for the width, subtract by 1 on each loop

for (int row = width; row >= 1; row--)
{
// Create inner loop for number of times to print to create triangle shape 

    for (int count = 1; count <= row; count++)
    {
        Console.Write(number);
    }

    Console.WriteLine();
}