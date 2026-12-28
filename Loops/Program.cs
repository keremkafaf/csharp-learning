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
