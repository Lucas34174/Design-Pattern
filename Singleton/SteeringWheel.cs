public class SteeringWheel
{
    private float currentAngle;
    private static SteeringWheel? instance = null;
    private SteeringWheel()
    {
        currentAngle = 0.0f;
        Console.WriteLine("Steering Wheel connected to car's Wheel");
    }
    public static SteeringWheel GetInstance()
    {
        if (instance != null)
        {
            return instance;
        }
        instance = new SteeringWheel();
        return instance;
    }
    public void Turn(float degrees)
    {
        if (Math.Abs(currentAngle + degrees) <= 540)
        {
            currentAngle += degrees;
            Console.WriteLine($"Steering wheel turned by {degrees}°. Total angle: {currentAngle}° towards {(currentAngle > 0 ? "right" : "left")}.");
        }
        else
        {
            Console.WriteLine("Impossible to turn any further");
        }
    }
    public void Reset()
    {
        currentAngle = 0;
        Console.WriteLine("Steering wheel reset to central position");
    }
}