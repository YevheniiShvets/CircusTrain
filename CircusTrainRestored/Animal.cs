namespace CircusTrain;

public class Animal(int id, bool carnivore, int size)
{
    public int Id { get; } = id;

    public bool Carnivore{get;} = carnivore;
    public int Size{get;} = size;
}