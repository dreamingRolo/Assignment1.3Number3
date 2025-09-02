/* Write a program in C# to read n number of values in an array and
 * display it in reverse order. */

Console.Write("Input the number of elements to store in the array:");

int userInputArrayLength = Convert.ToInt32(Console.ReadLine());

Console.WriteLine($"Input {userInputArrayLength} number of elements in the array:");

int[] userArray = new int[userInputArrayLength];

for (int i = 0; i < userInputArrayLength; i++)
{
    Console.Write("element - {0}: ", i);
    userArray[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("The values stored in the array are: ");

for (int i = 0; i < userInputArrayLength; i++)
{
    Console.Write("{0} ", userArray[i]);
}

Console.WriteLine("\nThe values stored in the array in reverse are: ");

for (int i = userInputArrayLength - 1; i >= 0; i--)
{
    Console.Write("{0} ", userArray[i]);
}
