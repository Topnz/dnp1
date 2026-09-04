using Ex7Abba;

Console.WriteLine("Please type your first string:");
string a = Console.ReadLine();
        
Console.WriteLine("Please type your second string:");
string b = Console.ReadLine();

StringLogic stringLogic = new StringLogic();

string message = stringLogic.AddTwoStrings(a,b);

Console.WriteLine(message);