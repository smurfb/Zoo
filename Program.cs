class Program
{
    static void Main()
    {
        var zoo = new Zoo();

        zoo.Add(new Dog("Pluto"));
        zoo.Add(new Cat("Tequila"));


        foreach (var a in zoo.All())
        {
            Console.WriteLine($"{a}: {a.Speak()}");
        }

        foreach (var a in zoo.All())
        {
            if (a is ITrainable t)
            {
                t.Train();
            }
            else
            {
                Console.WriteLine($"{a.Name} är oträningsbar och olydig");
            }
        }


    }


}