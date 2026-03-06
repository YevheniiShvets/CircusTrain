namespace CircusTrain;

public class Wagon(int wagonId) : IComparable<Wagon>
{
    private int WagonId { get; set; } = wagonId;
    public int Size = 10;
    public readonly List<Animal> Passengers = [];
    public bool Experimental = false;

    public int CompareTo(Wagon? other)
    {
        return WagonId.CompareTo(other.WagonId);
    }
}