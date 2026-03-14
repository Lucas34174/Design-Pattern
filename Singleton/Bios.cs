public class Bios
{
    public string Version { get; private set; }
    private float cpuVoltage;
    private bool isPostPassed;
    private static Bios? instance = null;
    private Bios(string version)
    {
        Version = version;
        isPostPassed = false;
        Console.WriteLine($"Bios version: {version}");
    }
    public static Bios GetInstance(string version)
    {
        if (instance != null)
        {
            return instance;
        }
        instance = new Bios(version);
        return instance;
    }
    private void ExecutPost()
    {
        Console.WriteLine("Checking CPU...");
        Console.WriteLine("Checking RAM...");
        Console.WriteLine("Checking Hard disk...");
        Console.WriteLine("Checking Complete successfully...OK");
        Console.WriteLine("Computer ready to boot...");
        isPostPassed = true;
    }
    public void AjustVolt(float newVolt)
    {
        if (isPostPassed)
        {
            cpuVoltage = newVolt;
            Console.WriteLine("Bios Voltage adjust to " + cpuVoltage);
        }
    }
    public void displayStatus()
    {
        Console.WriteLine("BIOS Status");
        Console.WriteLine($"Status POST:{(isPostPassed ? "Success" : "Failed")}");
        Console.WriteLine($"Current Voltage: {cpuVoltage}V");
    }
}