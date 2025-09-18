public class Zoo
{
    private readonly List<Animal> _animals = new();
    public void Add(Animal a) => _animals.Add(a);

    public IEnumerable<Animal> All() => _animals;

}