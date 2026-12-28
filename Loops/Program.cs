// for loop
for (int i = 0; i < 5; i++)
{
  Console.WriteLine(i);
}

// while loop
int health = 3;

while (health > 0)
{
  Console.WriteLine($"Player is alive. Health: {health}");
  health--;
}

// do-while loop
int attempts = 0;
do
{
  attempts++;
  Console.WriteLine($"Attempt number {attempts}");
} while (attempts < 3);


// Break - Continue

//* break
for (int count = 0; count < 10; count++)
{
  if (count == 5)
  {
    break; // breaks the loop if it is 5
  }
  // otherwise log the count
  Console.WriteLine(count);
}

// executed after the loop breaks
Console.WriteLine("Loop ended.");

//* continue
for (int j = 0; j < 6; j++)
{
  if (j == 3)
  {
    continue; // do nothing and restart the loop with the next number
  }

  // otherwise log j
  Console.WriteLine(j);
}


// managing while loops with break

while (true)
{
  Console.Write("Type 'exit' to stop the loop: ");
    string userInput = Console.ReadLine();

    if (userInput.ToLower() == "exit")
    {
        break;
    }

    Console.WriteLine($"You entered: {userInput}");
}

Console.WriteLine("Goodbye, You've exited successfully!");


// using continue in while loops
int currentSlot = 0;
while (currentSlot < 5)
{
  currentSlot++;

  if (currentSlot == 3)
  {
    Console.WriteLine($"Skipping item slot {currentSlot}.");
    continue;
  }

  Console.WriteLine($"Successfully processed item in slot {currentSlot}");
}

Console.WriteLine("Inventory scan complete!");
