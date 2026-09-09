
using Ex15KthLargestNumber;

Logic logic = new Logic();

int[] numbers = new[] { 2, 5, 1, 6, 7, 2, 7,625,13,51,5,15,31};

int number = logic.LargestNumber(numbers, 2-1);

foreach (int numberss in numbers)
{
    Console.WriteLine(numberss);
}

Console.WriteLine(number);