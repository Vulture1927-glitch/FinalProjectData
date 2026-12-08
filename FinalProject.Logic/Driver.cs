namespace Classlib;

public class Driver
{
    public string Name { get; set; }
    public double Rating { get; set; }
    public int Deliveries { get; set; }

    public Driver (string name) 
    {
        Name = name;
        Rating = 0;
        Deliveries = 0;
    }
    public Driver () : this("") {}
}
