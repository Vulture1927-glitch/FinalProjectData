// namespace Classlib;

// //Owner: Isaac
// //Menu shared by the console and the Blazor page.
// //Do not reimplement a heap, hash map, stack, queue, or sort here.
// //Clock starts at 12:00. Order numbers start at 2001.
// //A standard deadline is 30 minutes out. An express deadline is 15 minutes out.

public class DeliverySystem
{
    public string ClockText => DateTime.Now.ToString("HH:mm");

    public string PlaceOrder(string customer, string items, bool isExpress) {
    //     Order.Number == 2001 + List.Count &&
    //     Order.Customer == customer &&
    //     Order.Items == items &&
    //     Order.IsExpress == isExpress && 
    //     Order.Deadline == (isExpress ? 15 : 30) + DateTime.Now.Hour * 60 + DateTime.Now.Minute &&
    //     Order.Status == "Waiting" &&
    //     Order.DriverName == DriverNextInQueue ?;
    //     AssignNextOrder()  &&
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");
    }


    public string DriverReady(string driverName) {
    // //Next in driver queue
    //     Driver.Name == driverName &&
    //     //Driver's rating
    //     Driver.Rating == 0 &&
    //     //Deliveries should increment, temp as cancelation exsists
    //     Driver.Deliveries++;
        throw new NotImplementedException("Tests/Isaac/DeliverySystemTests.cs");
    }

    public string AssignNextOrder() {
        // public queue<Order> orders = new queue<Order>();
        // if(orders.Count > 0)
        // {
        //     Order order = orders.Dequeue();
        //     order.Status = "Assigned";
        //     order.DriverName = DriverNextInQueue;
        //     return $"Order {order.Number} assigned to driver {order.DriverName}.";
        // }
        // else
        // {
        //     return "No orders to assign.";
        // }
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
