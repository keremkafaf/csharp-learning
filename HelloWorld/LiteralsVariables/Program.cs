/*
string
char
int
double
bool
*/

Console.WriteLine("Hello");        // string literal - uses double quotes
Console.WriteLine('H');            // char literal - uses single quote for ONE character
Console.WriteLine(42);             // int literal - just a number
Console.WriteLine(3.14);           // decimal literal - needs the decimal point
Console.WriteLine(true);           // bool literal - true or false


Console.WriteLine("42" + "1");     // Text concatenation: "421"
Console.WriteLine(42 + 1);         // Math: 43


string name = "Kerem";
int age = 18;
double temperature = 24.6;
bool isRaining = true;

int messageCount = 5;
Console.WriteLine(messageCount + 1);

var newName = "Kemal Kerem"; // automatically sets to string
var newAge = 22; // automatically sets to integer


//* exercise: work with literals and variables

string fullName = "Kemal Kerem Kafaf";
int currentAge = 18;
var birthYear = 2008;

Console.WriteLine($"{fullName} - {currentAge} - {birthYear}"); // Kemal Kerem Kafaf - 18 - 2008
currentAge = 19; // reassigning
Console.WriteLine($"{currentAge}"); // 19
