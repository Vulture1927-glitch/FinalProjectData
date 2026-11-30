namespace Classlib;

public class Order
{
    public int Number { get; set; }
    public string Customer { get; set; } = "";
    public string Items { get; set; } = "";
    public bool IsExpress { get; set; }

    //12:30 stored as 12 * 60 + 30.
    public int Deadline { get; set; }

    public string Status { get; set; } = "Waiting";
    public string DriverName { get; set; } = "";
}
