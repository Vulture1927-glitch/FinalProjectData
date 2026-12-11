namespace Classlib;
using Classlib;

// //Owner: Isaac
// //Menu shared by the console and the Blazor page.
// //Do not reimplement a heap, hash map, stack, queue, or sort here.
// //Clock starts at 12:00. Order numbers start at 2001.
// //A standard deadline is 30 minutes out. An express deadline is 15 minutes out.

public class DeliverySystem
{
    public string ClockText => DateTime.Now.ToString("HH:mm");
    public Queue<Order> orders = new Queue<Order>();

    //(Massimo) I added these so the code will run, change it if you like
    public DriverQueue driverQueue = new DriverQueue();
    public List<Driver> allDrivers = new List<Driver>();

    public string PlaceOrder(string customer, string items, bool isExpress) {
        orders.Enqueue(new Order { Number = 2001 + orders.Count,
        Customer = customer,
        Items = items,
        IsExpress = isExpress,
        Deadline = (isExpress ? 15 : 30)
        + DateTime.Now.Hour * 60 + DateTime.Now.Minute,
        Status = "Waiting",
        DriverName = driverQueue.Peek().Name });
        return AssignNextOrder();
        // throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");
    }


    public string DriverReady(string driverName)
    {
        if (string.IsNullOrWhiteSpace(driverName))
            return "Driver name is required.";

        Driver driver = new Driver(driverName);

        if (!driverQueue.TryEnqueue(driver))
            return $"{driverName} is already in line.";

        driverQueue.TryEnqueue(driver);
        allDrivers.Add(driver);

        return $"{driverName} is ready.";
    }

    public string AssignNextOrder() {
         if(orders.Count > 0)
         {
             Order order = orders.Dequeue();
             order.Status = "Assigned";
             order.DriverName = driverQueue.Peek().Name;
             return $"Order {order.Number} assigned to driver {order.DriverName}.";
         }
         else
         {
             return "No orders to assign.";
         }
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");
    }



    public string MarkDelivered(int orderNumber, int rating) =>
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");

    public string TrackOrder(int orderNumber) =>
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");

    public string CancelLastOrder() =>
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");

    public string AdvanceClock(int minutes) =>
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");

    public string DriverReport() =>
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");

    public string SearchRating(double rating) => 
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");
}
