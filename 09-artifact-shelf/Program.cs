List<Artifact> artifacts = new List<Artifact>();

Artifact A1 = new Artifact("Dummy", "Taiwan", 7);
Artifact A2 = new Artifact("Cone", "Japan", 3);
Artifact A3 = new Artifact("Mug", "Etopia", 10);
Artifact A4 = new Artifact("Ball", "USA", 1);

artifacts.Add(A1);
artifacts.Add(A2);
artifacts.Add(A3);
artifacts.Add(A4);

Console.WriteLine($"Artifact Count: {artifacts.Count}");

foreach (var artifact in artifacts)
{
    Console.WriteLine($"{artifact.Name} originated from {artifact.Origin} with risk factor at {artifact.Risk}");
}

Artifact A5 = new Artifact("Ski", "Norway", 2);

artifacts.Add(A5);

Console.WriteLine($"New Artifact Count: {artifacts.Count}");

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.
