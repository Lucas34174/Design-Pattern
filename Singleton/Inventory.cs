public class Census
{
    private Dictionary<string, List<string>> registry;
    private static Census? instance = null;
    private Census()
    {
        registry = new Dictionary<string, List<string>>();
        Console.WriteLine("Census Central register initialised.");
    }
    public static Census GetInstance()
    {
        if (instance == null)
        {
            instance = new Census();
        }
        return instance;
    }
    public void RegisterResource(string category, string resourceName)
    {
        if (!registry.ContainsKey(category))
        {
            registry[category] = new List<string>();
        }
        if (!registry[category].Contains(resourceName))
        {
            registry[category].Add(resourceName);
            Console.WriteLine($"{resourceName} is added to {category} category.");
        }
    }
    public void GenerateReport()
    {
        Console.WriteLine("CENSUS REPORT");
        foreach (var entry in registry)
        {
            Console.WriteLine($"Category: {entry.Key}");
            foreach (var item in entry.Value)
            {
                Console.WriteLine($"  - {item}");
            }
        }
    }
}