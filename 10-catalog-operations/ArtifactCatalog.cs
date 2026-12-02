public class ArtifactCatalog
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        // TODO
        artifacts.Add(artifact);
    }

    public void PrintAll()
    {
        foreach (var item in artifacts)
        {
            Console.WriteLine($"{item.Name}, {item.Origin} ");
        }
    }

    public Artifact? FindByName(string name)
    {
        for (int i = 0; i < artifacts.Count; i++)
        {
            if (artifacts[i].Name == name)
            {
                return artifacts[i];
            }
        }

        return null;
    }
}
