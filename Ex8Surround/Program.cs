using Ex8Surround;

string inner = Console.ReadLine();
string outerWrapper = Console.ReadLine();

Logic logic = new Logic();

string message = logic.SurroundString(inner, outerWrapper);

Console.WriteLine(message);