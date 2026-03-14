public class PacketManager
{
    private string osName;
    private List<string> installedPackets;
    private static PacketManager? instance = null;
    private PacketManager(string os)
    {
        osName = os;
        installedPackets = new List<string>();
    }
    public static PacketManager GetInstance(string os)
    {
        if (instance != null)
        {
            return instance;
        }
        instance = new PacketManager(os);
        return instance;
    }
    public void InstallPacket(string packetName)
    {
        if (!installedPackets.Contains(packetName))
        {
            installedPackets.Add(packetName);
            Console.WriteLine($"{packetName} successfully installed in {osName}");
        }
        else
        {
            Console.WriteLine($"{packetName} is already installed");
        }
    }
    public void UninstallPacket(string packetName)
    {
        if (installedPackets.Contains(packetName))
        {
            installedPackets.Remove(packetName);
            Console.WriteLine($"{packetName} is successfully uninstalled");
        }
        else
        {
            Console.WriteLine($"{packetName} is not installed");
        }
    }
    public void ListPackets()
    {
        Console.WriteLine("Installed Packets List");
        foreach (string packet in installedPackets)
        {
            Console.WriteLine($" - {packet}");
        }
        Console.WriteLine("Total : " + installedPackets.Count);
    }
}