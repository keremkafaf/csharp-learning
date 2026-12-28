Console.WriteLine("Welcome.");

// ----

Console.Write("What is your favorite color? ");
string favoriteColor = Console.ReadLine() ?? "";
Console.WriteLine("Oh, I love " + favoriteColor + " too!");

// ----

Console.Write("What is your name? ");
string name = Console.ReadLine() ?? "";
string greeting = $"Welcome, {name.ToUpper()}!";
Console.WriteLine(greeting);

// ----

//* task: creating a personalized greeting
Console.WriteLine("Welcome to the greeting program!");

Console.Write("What is your name? ");
string username = Console.ReadLine() ?? "";

Console.WriteLine($"Hello, {username.ToUpper()}! It's great to meet you.");

// ----

//* task: interact with user program

Console.Write("What is your name again? ");
string username2 = Console.ReadLine() ?? "";

Console.Write("How old are you? ");
string age = Console.ReadLine() ?? "";

Console.WriteLine($"{username2.ToUpper()} | {age}");
