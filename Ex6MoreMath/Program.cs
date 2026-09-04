using MathLib;

int simpleCalcWhichIsShortForCalculator = Calculator.Add(2,2);

Console.WriteLine(simpleCalcWhichIsShortForCalculator);

int[] collectionOfNumbers = new[]{2,4,5,6,6,6};

int placeHolderNamedNonObject = Calculator.Add(collectionOfNumbers);

Console.WriteLine(placeHolderNamedNonObject);

Calculator.HighestNumber();