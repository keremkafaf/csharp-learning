// if statement
int total = 17;

if (total >= 15)
{
  Console.WriteLine("You win!");
}
else // else alternative statement
{
  Console.WriteLine("Sorry, you lose.");
}


bool hasTicket = true;
int age = 18;

if (hasTicket) // if hasTicket is true
{
    if (age >= 18) // if over 18
    {
        Console.WriteLine("Entry granted.");
    }
    else // if below 18
    {
        Console.WriteLine("Minors must be accompanied by an adult.");
    }
}
else // if hasTicket is false
{
  Console.WriteLine("You don't have a ticket.");
}


//* exercise: dice game
