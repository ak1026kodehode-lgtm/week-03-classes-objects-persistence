public class Beacon
{
    public int Frequency { get; set; }
    public static int CreatedCount { get; set; }

    public Beacon(int frequency)
    {
        Frequency = frequency;
        CreatedCount++;
        // TODO: Oppdater CreatedCount.
    }
}
