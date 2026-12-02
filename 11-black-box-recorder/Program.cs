string path = "blackbox.txt";

// TODO: Hvis filen ikke finnes, skriv eksempeldata.

if (!File.Exists(path))
{
    File.WriteAllText(path, "example:\nlorem ipsum\n \nThis is just example text");
    Console.WriteLine($"{path} didn't exist, file automaticly added.");
}
else
{
    string[] text = File.ReadAllLines(path);

    foreach (string line in text)
    {
        Console.WriteLine(line);
    }
}

// TODO: Les så alle linjene og skriv dem ut.
