public class AC
{
    private string ModelName;
    private List<string> connectedAPs;
    private static AC? instance = null;
    private AC(string name)
    {
        ModelName = name;
        connectedAPs = new List<string>();
        Console.WriteLine("AC: " + ModelName);
    }
    public static AC getInstance(string name = "Unknow")
    {
        if (instance != null)
        {
            return instance;
        }
        instance = new AC(name);
        return instance;
    }
    public void connectAP(string name)
    {
        if (connectedAPs.Contains(name))
        {
            Console.WriteLine($"{name} is already connected");
        }
        else
        {
            connectedAPs.Add(name);
            Console.WriteLine($"{name} is successfully connected to {ModelName}");
        }
    }
    public void deconnectAP(string name)
    {
        if (connectedAPs.Contains(name))
        {
            connectedAPs.Remove(name);
            Console.WriteLine($"{name} is disconnected from {ModelName}");
        }
        else
        {
            Console.WriteLine($"{name} is not connected to {ModelName}");
        }
    }
    public void listAP()
    {
        Console.WriteLine($"--- AP List (AC : {ModelName}) ---");
        foreach (string ap in connectedAPs)
        {
            Console.WriteLine($" AP : {ap}");
        }
        Console.WriteLine($" Total: {connectedAPs.Count} APs");
    }
}