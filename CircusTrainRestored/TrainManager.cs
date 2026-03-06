namespace CircusTrain;


public class TrainManager
{
    private int _wagonCount = 0;
    public int ExperimentalCount{get; set;}
    
    // LOGIC FUNCTIONS

    private void AddAnimal(Animal animal, List<Wagon> wagons,  List<Wagon> train)
    {
        foreach (var w in wagons)
        {
            if (w.Size == 0) continue;
            if (w.Size >= animal.Size && SafeTests(animal, w))
            {
                w.Passengers.Add(animal);
                w.Size -= animal.Size;
                FullWagonCheck(w, wagons, train);
                return;
            }
        }
        var newWagon =  new Wagon(_wagonCount++);
        wagons.Add(newWagon);
        newWagon.Passengers.Add(animal);
    }


    private bool SafeTests(Animal newAnimal, Wagon wagon)
    {
        foreach (var animal in wagon.Passengers)
        {
            if (!newAnimal.Carnivore) continue;
            if (ExperimentalCount > 0 && wagon.Passengers.Count == 1 && animal.Size < 5 && newAnimal.Size < 5)
            {
                wagon.Experimental = true;
                ExperimentalCount--;
                //Console.WriteLine("Experimental");
                return true;
            } // Experimental
            //Console.WriteLine(ExperimentalCount);
            if (animal.Carnivore)
            {
                return false;
            } // If carnivore is there already
            if (!animal.Carnivore && newAnimal.Size >= animal.Size)
            {
                return false;
            } // If carnivore is bigger/equals to any herbivore already inside
        }
        return true;
    }

    public void LoopThrough(int size, bool carnivore, List<Animal> animals,  List<Wagon> wagons, List<Wagon> train)
    {
        for (var i = animals.Count - 1; i >= 0; i--)
        {
            var animal = animals[i];
            if (animal.Size != size || animal.Carnivore != carnivore) continue;
            AddAnimal(animal, wagons, train);
            animals.Remove(animal);
        }
    }
    
    private void FullWagonCheck(Wagon wagon, List<Wagon> wagons,  List<Wagon> train)
    {
        if (wagon.Size != 0 && !wagon.Experimental || (!wagon.Passengers.First().Carnivore && ExperimentalCount!=0)) return;
        //Console.WriteLine("Wagon Lock");
        train.Add(wagon);
        wagons.Remove(wagon);
    }
}