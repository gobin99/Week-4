namespace ClassObjectMethods
{
    class Program
    {
        static void Main()
        {
            // Add Task 1 to Task 6 here, in this order.
            Student student1 = new Student();
            student1.Name="Sumit Mahat";
            student1.Age=22;
            student1.Course="Computing";

            Student student2 = new Student();
            student2.Name="Gobin chhantyal";
            student2.Age=20;
            student2.Course="Computing";

            Student.StudentCount=2;


            Console.WriteLine($"Student 1: {student1.Name}, {student1.Age}, {student1.Course}");
            Console.WriteLine($"Student 2: {student2.Name}, {student2.Age}, {student2.Course}");
            Console.WriteLine($"Static field Student.StudentCount: {Student.StudentCount}");
            Console.WriteLine();

            Calculator calc = new Calculator();
            calc.PrintWelcome();

            int sum = calc.Add(7,3);
            Console.WriteLine($"Add(7,3): {sum}");
            Console.WriteLine($"Add(9): {calc.Add(9)}");
            Console.WriteLine($"Multiply(9,9): {calc.Multiply(9,9)}");
            Console.WriteLine();

            ParameterDemo demo = new ParameterDemo();

            int score = 5;
            demo.Increase(ref score);
            Console.WriteLine($"Score after Increase(ref): {score}");

            demo.GetFullName(out string fullName);
            Console.WriteLine($"Full name from out: {fullName}");

            Console.WriteLine($"SumAll(1, 2, 3, 4, 5): {demo.SumAll(1, 2, 3, 4, 5)}");

            Console.WriteLine();

            Player defaultPlayer = new Player();
            Player configuredPlayer = new Player("Amina", 3, 100);

            Console.WriteLine($"Default player: {defaultPlayer.PlayerName}, level {defaultPlayer.Level}, health {defaultPlayer.Health}");
            Console.WriteLine($"Configured player: {configuredPlayer.PlayerName}, level {configuredPlayer.Level}, health {configuredPlayer.Health}");
            Console.WriteLine();

            Console.Write("Enter a day (e.g. Sunday): ");
            string? dayInput = Console.ReadLine();
            string day = dayInput?.Trim() ??"";

            DayType dayType =
            day.Equals("Friday", StringComparison.OrdinalIgnoreCase) || day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)? DayType.Weekend:DayType.Weekday;

            Console.WriteLine($"It is: {dayType}");

            Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
            Book secondBook = firstBook with
            {
                Title = "The Lord of the Rings",
                Price = 19.99
            };

            Console.WriteLine($"First book: {firstBook}");
            Console.WriteLine($"Second book: {secondBook}");

            (string title, string author, double price) = secondBook;
            Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
            Console.WriteLine();


            // ---- Task 6 ----
int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = marks / total * 100;          // BUG: integer division first
    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}
Console.WriteLine();
Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}

        }
    }
}