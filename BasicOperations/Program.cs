int score = 95;
decimal price = 19.99m;
double average = 87.5;


int a = 7;
int b = 2;
Console.WriteLine(a / b);        // Output: 3 (integer division truncates)

decimal c = 7m;
decimal d = 2m;
Console.WriteLine(c / d);        // Output: 3.5 (keeps the decimal)

// operators
Console.WriteLine(10 % 2);   // Output: 0 (10 is even)
Console.WriteLine(11 % 2);   // Output: 1 (11 is odd)

// compound assignment operators
int newScore = 50;
newScore = newScore + 10;    // Standard way: score is 60
newScore += 10;           // Shorthand: score is 70

// converting types
Console.Write("Enter your age: ");
string ageInput = Console.ReadLine();
int age = Convert.ToInt32(ageInput);
// int age = int.Parse(ageInput); --> does the same exact thing
int nextYear = age + 1;
Console.WriteLine($"Next year you'll be {nextYear}");



/* Assignment between numerical types

To convert between numeric types
( such as between decimal`<numeric>` and ` <numeric>`),
use a cast operation by specifying the target type in parentheses:int

You can also broadcast to maintain decimal accuracy during splitting:
*/
int first = 7;
int second = 2;
decimal result = (decimal)first / (decimal)second;
Console.WriteLine(result);           // Output: 3.5


//* exercise: build a tip and bill amount calculator

// Collect the bill amount and tip percentage
Console.WriteLine("Enter your bill details:\n");

Console.Write("Bill amount:    ");
decimal billAmount = Convert.ToDecimal(Console.ReadLine());

Console.Write("Tip percentage: ");
decimal tipPercentage = Convert.ToDecimal(Console.ReadLine());

// Display the entered values
Console.WriteLine("\nBill Details:");
Console.WriteLine($"   Bill Amount: {billAmount}");
Console.WriteLine($"   Tip Percentage: {tipPercentage}%");

// Calculate the tip and total
decimal tipAmount = billAmount * (tipPercentage / 100);
decimal totalAmount = billAmount + tipAmount;

// Display the results
Console.WriteLine($"\nTip amount: {tipAmount}$");
Console.WriteLine($"Total amount: {totalAmount}$");


// ----

//* challenge: convert Fahrenheit to Celsius

// ask for the values
Console.Write("Enter a fahrenheit value: ");
decimal fahrenheit = Convert.ToDecimal(Console.ReadLine());
decimal celsius = (fahrenheit - 32) / 1.8M;

// display the results
Console.WriteLine(fahrenheit + " Fahrenheit in Celsius: " + Convert.ToInt32(celsius));
