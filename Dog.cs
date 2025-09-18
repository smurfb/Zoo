public class Dog : Animal, ITrainable
{
    public Dog(string name) : base(name) { }

    public override string Speak()
    {
        return "Voff voff!";
    }
    public void Train()
    {
        Console.WriteLine($"{Name} lär sig sitta och skälla");
    }
}