using Ex13SumsAndQuestionMarks;

Logic logic = new Logic();

string s = logic.GenerateRandomString(2000);

Console.WriteLine(s);

string ss = logic.FindSums(s);

Console.WriteLine(ss);
    