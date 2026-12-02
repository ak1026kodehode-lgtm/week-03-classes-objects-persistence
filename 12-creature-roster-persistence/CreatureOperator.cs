public class CreatureOperator
{
    public string ToFileLine(Creature creature)
    {
        return $"{creature.Name}|{creature.Species}|{creature.Energy}";
    }

    public Creature ValidateCreature(string creature)
    {
        int pipeCount = 0;

        foreach (char c in creature)
        {
            if (c == '|')
            {
                pipeCount++;
            }
        }

        if (pipeCount != 2)
        {
            Console.WriteLine("Warning: Invalid line found, 3 attributes must be splitted via '|'\n \n");
            return null;
        }

        string[] creatureAttr = creature.Split("|");

        int energy = 0;

        if (string.IsNullOrEmpty(creatureAttr[0]) || string.IsNullOrEmpty(creatureAttr[1]) 
            || !int.TryParse(creatureAttr[2], out energy))
        {
            Console.WriteLine("Warning: Invalid line found, there can be no blank attributes and attr3 must be an INT\n \n");
            return null;
        }

        return new Creature(creatureAttr[0], creatureAttr[1], energy);
    }
}