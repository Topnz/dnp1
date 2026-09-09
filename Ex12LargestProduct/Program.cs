using Ex12LargestProduct;

string numbers = 
    "73167176531330624919225119674426574742355349194934" +
    "96983520312774506326239578318016984801869478851843" +
    "85861560789112949495459501737958331952853208805511";

Class1 exercise = new Class1();

// Opgave 1
Console.WriteLine("===== OPGAVE 1 =====");
exercise.LargestProduct(numbers, 4);


// Opgave 2
Console.WriteLine("===== OPGAVE 2 =====");

bool containsProduct = exercise.ContainsProduct(numbers, 5832);

Console.WriteLine($"Return value: {containsProduct}");
Console.WriteLine();


// Opgave 3
Console.WriteLine("===== OPGAVE 3 =====");

bool sameValueSum = exercise.SameValueSum(numbers);

Console.WriteLine($"Return value: {sameValueSum}");
