namespace Ex3;

public class Person
{
    public string Name { get; private set; } = "None";

    public Person(string name)
    {
        this.Name = name;
    }
    
    public void Introduce()
    {
        Console.WriteLine($"Hi, I am {Name}");
    }
}

