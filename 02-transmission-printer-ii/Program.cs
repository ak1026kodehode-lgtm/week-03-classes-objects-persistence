class Program
{
    static void Main()
    {
        PrintTransmission("System ready");
        PrintTransmission("Dock", "Gate unlocked");
        PrintTransmission("Dock 5", "Gates Lockdown", true);

        // TODO: Kall også din tredje overload.
    }

    static void PrintTransmission(string message)
    {
        Console.WriteLine($"[UNKNOWN] {message}");
    }

    static void PrintTransmission(string sender, string message)
    {
        Console.WriteLine($"[{sender}] {message}");
    }

    static void PrintTransmission(string sender, string message, bool priority)
    {
        if (priority)
        {
            Console.WriteLine($"IMPORTANT: [{sender}] {message}");
        }
        else
        {
            Console.WriteLine($"[{sender}] {message}");
        }
    }

    // TODO: Lag tredje overload.
}