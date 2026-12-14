string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

InitializeFile();
List<Creature> creatures1 = LoadFile();

foreach (var creature in creatures1)
{
    if (creature == null)
    {
        continue;
    }

    Console.WriteLine($"Name: {creature.Name}\nSpecies: {creature.Species}\nEnergy: {creature.Energy}\n \n");
}

void InitializeFile()
{
    if (!File.Exists(path))
    {
        Console.WriteLine($"File dont exist, creating file {path}\n");

        CreatureOperator operators = new CreatureOperator();

        List<string> creatureStrings = new List<string>();

        foreach (var creature in creatures)
        {
            creatureStrings.Add(operators.ToFileLine(creature));
        }

        File.WriteAllLines(path, creatureStrings);
    }
}

List<Creature> LoadFile()
{
    if (!File.Exists(path))
    {
        return new List<Creature>();
    }

    Console.WriteLine($"File exists, reading file\n");
    
    CreatureOperator operators = new CreatureOperator();
    List<Creature> loadedCreatures = new List<Creature>();
    string[] creaturesFromFile = File.ReadAllLines(path);

    foreach (string line in creaturesFromFile)
    {
        Creature? creature = operators.ValidateCreature(line);

        if (creature != null)
        {
            loadedCreatures.Add(creature);
        }
    }

    return loadedCreatures;
}

// TODO: Konverter objektene til linjer og skriv dem til fil.
// TODO: Les filen.
// TODO: Rekonstruer gyldige Creature-objekter i en ny liste.
// TODO: Skriv resultatet.
