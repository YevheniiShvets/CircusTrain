using CircusTrain;

var rand = new Random();
var animals = new List<Animal>();
var wagons = new List<Wagon>();
var train= new List<Wagon>();
int[] sizes = [1,3,5];



while (true)
{
    var manager = new TrainManager();
    
    animals.Clear();
    wagons.Clear();
    train.Clear();
    manager.ExperimentalCount=4;
    Console.WriteLine(
        "Welcome to Circus Train Manager \nOptions: \n1. Manual input \n2. Random animals (Testing) \n3. Pre-defined list (WIP) \n4. Exit");

    var input = Convert.ToInt32(Console.ReadLine());
    switch (input)
    {
        case 1:
            Console.WriteLine("Manual input of animals");
            ManualInput();
            SortingAnimals(manager);
            EndOutput();
            continue;
        case 2:
            RandomAnimals();
            Console.WriteLine("<Animals Generated> \nSorting...");
            SortingAnimals(manager);
            EndOutput();
            continue;
        case 3:
            Console.WriteLine("Function is currently work in progress \nReturning to manager");
            continue;
        case 4:
            Console.WriteLine("Exiting Circus Train Manager");
            return;
        default:
            Console.WriteLine("Invalid input.");
            break;
    }
}
/*
void ManualInput()
{
    // MANUAL
    Console.WriteLine("Small Herbivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, false , 1);
        animals.Add(animal);
    }
    Console.WriteLine("Medium Herbivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, false , 3);
        animals.Add(animal);
    }
    Console.WriteLine("Big Herbivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, false , 5);
        animals.Add(animal);
    }
    Console.WriteLine("Small Carnivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, true , 1);
        animals.Add(animal);
    }
    Console.WriteLine("Medium Carnivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, true , 3);
        animals.Add(animal);
    }
    Console.WriteLine("Big Carnivores:");
    for (var i = Convert.ToInt32(Console.ReadLine()); i > 0; i--)
    {
        var animal = new Animal(animals.Count+1, true , 5);
        animals.Add(animal);
    }
}
*/





void ManualInput()
{
    var carnivore = false;
    for(var i=0; i<sizes.Length; i++)
    {
        Console.WriteLine($"{(carnivore ? "Carnivores" : "Herbivores")} of size {sizes[i]}:");
        for (var input = Convert.ToInt32(Console.ReadLine()); input > 0; input--)
        {
            var animal = new Animal(animals.Count+1, carnivore , sizes[i]);
            animals.Add(animal);
        }
    }
    carnivore = !carnivore;
    for(var i=0; i<sizes.Length; i++)
    {
        Console.WriteLine($"{(carnivore ? "Carnivores" : "Herbivores")} of size {sizes[i]}:");
        for (var input = Convert.ToInt32(Console.ReadLine()); input > 0; input--)
        {
            var animal = new Animal(animals.Count+1, carnivore , sizes[i]);
            animals.Add(animal);
        }
    }
}




void RandomAnimals() {
// RANDOM ANIMALS

    Console.WriteLine("How many animals you want to sort?");

    var test = Convert.ToInt32(Console.ReadLine());


    for(var i=0; i<test; i++)
    {
        var food = rand.Next(2)==0;
        var size = rand.Next(sizes.Length);
        var animal = new Animal(i, food, sizes[size]);
        animals.Add(animal);
    
    
        //Console.WriteLine("Animal" + animal.Id + " " + animal.Carnivore + " " + animal.Size);
    }
}


// MAIN
void SortingAnimals(TrainManager manager) {
    while(animals.Count != 0)
    { 
        //Wagon wagon = new Wagon(wagonCount);
        //wagons.Add(wagon);
        //wagonCount++;
        
        manager.LoopThrough(1, false, animals, wagons, train);
        manager.LoopThrough(3, false, animals, wagons, train);
        manager.LoopThrough(5, false, animals, wagons, train);
    
    
        manager.LoopThrough(3, true, animals, wagons, train);
        manager.LoopThrough(1, true, animals, wagons, train);
    
        manager.LoopThrough(5, true, animals, wagons, train);

        for (var i=wagons.Count; i>0; i--)
        {   
            //Console.WriteLine("Before: " + wagons.Count);
            //Console.WriteLine($"Removing wagon: {i}");
            train.Add(wagons.ElementAt(i-1));
            wagons.Remove(wagons.ElementAt(i-1));
            //Console.WriteLine("After: " + wagons.Count);
        }
    }
}


// END OUTPUT
void EndOutput(){
    train.Sort();
    
    /* TEST
     
     */
    foreach (var wagon in wagons )
    {
        Console.WriteLine("THIS SHOULD NOT BE HERE!");
    }
    
    foreach (var wagon in train)
    {
        Console.WriteLine(" ");
        Console.Write("[ ");
        foreach (var animal in wagon.Passengers)
        {
            //Console.Write(" Animal" + animal.Id + ", " + animal.Carnivore + ", " + animal.Size + " |");
            Console.Write($" Animal_{animal.Id}, {(animal.Carnivore ? "Carnivore" : "Herbivore")}, {animal.Size}");
            Console.Write($"{(wagon.Experimental && !wagon.Passengers.Last().Equals(animal) ? " ||" : "")}");
            Console.Write($"{(!wagon.Experimental && !wagon.Passengers.Last().Equals(animal) ? " /" : "")}");
        }
        Console.Write($" ] ({10-wagon.Size}/10) {(wagon.Experimental ? "Experimental " : "")}");
    }

    Console.WriteLine("\n\n Total wagons: {0}\n", train.Count);
}