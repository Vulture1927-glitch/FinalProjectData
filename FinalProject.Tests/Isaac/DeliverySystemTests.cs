using Classlib;

namespace Tests.Isaac;

[Category("Isaac")]
[Category("Console")]
public class DeliverySystemTests
{
    [Test]
    [Description("The clock starts at 12:00, written with two-digit hours and minutes.")]
    public void Clock_StartsAtNoon()
    {
        var system = new DeliverySystem();

        Assert.That(system.ClockText, Is.EqualTo("12:00"));
    }

    [Test]
    [Description("A normal order at noon is #2001 and is due at 12:30.")]
    public void PlaceOrder_Standard_ReturnsTheGuideSentence()
    {
        var system = new DeliverySystem();

        Assert.That(system.PlaceOrder("Ana", "2 tacos, soda", false), Is.EqualTo("Order #2001 placed. Deliver by 12:30"));
    }

    [Test]
    [Description("An express order at noon is due 15 minutes later, at 12:15.")]
    public void PlaceOrder_Express_UsesAFifteenMinuteDeadline()
    {
        var system = new DeliverySystem();

        Assert.That(system.PlaceOrder("Ben", "pizza", true), Is.EqualTo("Order #2001 placed. Deliver by 12:15"));
    }

    [Test]
    [Description("A blank customer or blank items is rejected and does not use up an order number.")]
    public void PlaceOrder_BlankCustomerOrItems_DoesNotTakeANumber()
    {
        var system = new DeliverySystem();

        Assert.That(system.PlaceOrder("   ", "tacos", false), Is.EqualTo("Customer name is required."));
        Assert.That(system.PlaceOrder("Ana", "   ", false), Is.EqualTo("Items are required."));
        Assert.That(system.PlaceOrder("Ana", "tacos", false), Is.EqualTo("Order #2001 placed. Deliver by 12:30"));
    }

    [Test]
    [Description("The first driver is position 1. The next driver is position 2.")]
    public void DriverReady_AssignsPositionsFromTheFront()
    {
        var system = new DeliverySystem();

        Assert.That(system.DriverReady("Sam"), Is.EqualTo("Sam is in line (position 1)"));
        Assert.That(system.DriverReady("Jo"), Is.EqualTo("Jo is in line (position 2)"));
    }

    [Test]
    [Description("A driver already in line, or already out on a delivery, cannot sign in again.")]
    public void DriverReady_RejectsADuplicateOrADriverWhoIsOut()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ben", "pizza", true);
        system.DriverReady("Sam");

        Assert.That(system.DriverReady("Sam"), Is.EqualTo("Sam is already in line."));

        system.AssignNextOrder();

        Assert.That(system.DriverReady("Sam"), Is.EqualTo("Sam is out for delivery."));
    }

    [Test]
    [Description("The soonest deadline goes to the driver who has waited the longest, even if that order was placed second.")]
    public void AssignNext_MatchesSoonestDeadlineWithLongestWait()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "2 tacos, soda", false);
        system.PlaceOrder("Ben", "pizza", true);
        system.DriverReady("Sam");
        system.DriverReady("Jo");

        Assert.That(system.AssignNextOrder(), Is.EqualTo("Order #2002 (Ben, deliver by 12:15) assigned to Sam"));
    }

    [Test]
    [Description("When two orders share a deadline, the smaller order number goes out first.")]
    public void AssignNext_EqualDeadlines_ChoosesTheSmallerNumber()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "tacos", false);
        system.PlaceOrder("Ben", "pizza", false);
        system.DriverReady("Sam");

        Assert.That(system.AssignNextOrder(), Is.EqualTo("Order #2001 (Ana, deliver by 12:30) assigned to Sam"));
    }

    [Test]
    [Description("Assign needs both an order and a driver. Saying no to one side must not lose the other.")]
    public void AssignNext_WhenOneSideIsMissing_KeepsTheOther()
    {
        var ordersOnly = new DeliverySystem();
        ordersOnly.PlaceOrder("Ana", "tacos", false);
        Assert.That(ordersOnly.AssignNextOrder(), Is.EqualTo("No driver is waiting."));
        ordersOnly.DriverReady("Sam");
        Assert.That(ordersOnly.AssignNextOrder(), Is.EqualTo("Order #2001 (Ana, deliver by 12:30) assigned to Sam"));

        var driversOnly = new DeliverySystem();
        driversOnly.DriverReady("Sam");
        Assert.That(driversOnly.AssignNextOrder(), Is.EqualTo("No waiting order."));
        Assert.That(driversOnly.DriverReady("Sam"), Is.EqualTo("Sam is already in line."));
        driversOnly.PlaceOrder("Ana", "tacos", false);
        Assert.That(driversOnly.AssignNextOrder(), Is.EqualTo("Order #2001 (Ana, deliver by 12:30) assigned to Sam"));
    }

    [Test]
    [Description("Finishing a delivery sets the average rating and puts that driver behind anyone still waiting.")]
    public void MarkDelivered_AveragesRatingsAndReturnsTheDriverToTheBack()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "tacos", false);
        system.PlaceOrder("Ben", "pizza", false);
        system.PlaceOrder("Cara", "soup", false);
        system.DriverReady("Sam");
        system.DriverReady("Jo");

        system.AssignNextOrder();

        Assert.That(system.MarkDelivered(2001, 5), Is.EqualTo("Delivered. Sam's rating is now 5.0. Sam is back in line."));
        Assert.That(system.AssignNextOrder(), Is.EqualTo("Order #2002 (Ben, deliver by 12:30) assigned to Jo"));

        system.MarkDelivered(2002, 5);
        system.AssignNextOrder();

        Assert.That(system.MarkDelivered(2003, 4), Is.EqualTo("Delivered. Sam's rating is now 4.5. Sam is back in line."));
    }

    [Test]
    [Description("Ratings must be 1 through 5. An order that is not out for delivery cannot be rated.")]
    public void MarkDelivered_RejectsABadRatingOrAnOrderThatIsNotOut()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "tacos", false);
        system.DriverReady("Sam");
        system.AssignNextOrder();

        Assert.That(system.MarkDelivered(2001, 0), Is.EqualTo("Rating must be from 1 to 5."));
        Assert.That(system.MarkDelivered(2001, 6), Is.EqualTo("Rating must be from 1 to 5."));
        Assert.That(system.MarkDelivered(2001, 5), Is.EqualTo("Delivered. Sam's rating is now 5.0. Sam is back in line."));
        Assert.That(system.MarkDelivered(2001, 5), Is.EqualTo("Order #2001 is not out for delivery."));
        Assert.That(system.MarkDelivered(9999, 5), Is.EqualTo("Order #9999 was not found."));
    }

    [Test]
    [Description("Track prints the guide sentence, adds the driver once someone is assigned, and says when the number is unknown.")]
    public void TrackOrder_ShowsStatus_OrNotFound()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "2 tacos, soda", false);

        Assert.That(system.TrackOrder(2001), Is.EqualTo("#2001 Ana, 2 tacos, soda, Waiting, deliver by 12:30"));

        system.DriverReady("Sam");
        system.AssignNextOrder();

        Assert.That(system.TrackOrder(2001), Is.EqualTo("#2001 Ana, 2 tacos, soda, Out for delivery, deliver by 12:30, driver Sam"));
        Assert.That(system.TrackOrder(2002), Is.EqualTo("Order #2002 was not found."));
    }

    [Test]
    [Description("Cancel removes only the newest placed order, and only when that order is still waiting. Then the one under it can be cancelled.")]
    public void CancelLast_OnlyTheMostRecentWaitingOrder()
    {
        var system = new DeliverySystem();

        Assert.That(system.CancelLastOrder(), Is.EqualTo("No order to cancel."));

        system.PlaceOrder("Ana", "tacos", false);
        system.PlaceOrder("Ben", "pizza", true);

        Assert.That(system.CancelLastOrder(), Is.EqualTo("Order #2002 cancelled."));
        Assert.That(system.TrackOrder(2002), Is.EqualTo("#2002 Ben, pizza, Cancelled, deliver by 12:15"));
        Assert.That(system.CancelLastOrder(), Is.EqualTo("Order #2001 cancelled."));
    }

    [Test]
    [Description("If the newest order is already out for delivery, cancel stops. It must not cancel the older waiting order.")]
    public void CancelLast_WhenTheNewestIsAssigned_DoesNotCancelTheOlderOne()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "tacos", false);
        system.PlaceOrder("Ben", "pizza", true);
        system.DriverReady("Sam");
        system.AssignNextOrder();

        Assert.That(system.CancelLastOrder(), Is.EqualTo("Order #2002 is already out for delivery and cannot be cancelled."));
        Assert.That(system.TrackOrder(2001), Is.EqualTo("#2001 Ana, tacos, Waiting, deliver by 12:30"));
        Assert.That(system.TrackOrder(2002), Does.Contain("Out for delivery"));
    }

    [Test]
    [Description("A cancelled order stays in the heap until assign time, and assign must skip it.")]
    public void AssignNext_SkipsCancelledOrders()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "2 tacos, soda", false);
        system.PlaceOrder("Ben", "pizza", true);
        system.CancelLastOrder();
        system.DriverReady("Sam");

        Assert.That(system.AssignNextOrder(), Is.EqualTo("Order #2001 (Ana, deliver by 12:30) assigned to Sam"));
    }

    [Test]
    [Description("Moving the clock changes later deadlines only. Format times as 13:05 and wrap noon plus 12 hours to 00:00.")]
    public void AdvanceClock_KeepsOldDeadlinesAndWrapsTheClock()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("Ana", "tacos", false);

        Assert.That(system.AdvanceClock(65), Is.EqualTo("Clock is now 13:05"));
        Assert.That(system.ClockText, Is.EqualTo("13:05"));
        Assert.That(system.TrackOrder(2001), Does.Contain("deliver by 12:30"));
        Assert.That(system.PlaceOrder("Ben", "pizza", false), Is.EqualTo("Order #2002 placed. Deliver by 13:35"));
        Assert.That(system.AdvanceClock(0), Is.EqualTo("Minutes must be greater than 0."));
        Assert.That(system.AdvanceClock(-5), Is.EqualTo("Minutes must be greater than 0."));
        Assert.That(system.ClockText, Is.EqualTo("13:05"));

        var midnight = new DeliverySystem();
        Assert.That(midnight.AdvanceClock(12 * 60), Is.EqualTo("Clock is now 00:00"));
    }

    [Test]
    [Description("The driver report is lowest rating first, then name A to Z. Search uses that order and prints one decimal place.")]
    public void DriverReport_SortsByRatingThenNameSoSearchCanFindOne()
    {
        var system = new DeliverySystem();
        system.PlaceOrder("A", "a", false);
        system.PlaceOrder("B", "b", false);
        system.PlaceOrder("C", "c", false);
        system.DriverReady("Sam");
        system.DriverReady("Alex");
        system.DriverReady("Jo");
        system.AssignNextOrder();
        system.MarkDelivered(2001, 5);
        system.AssignNextOrder();
        system.MarkDelivered(2002, 5);
        system.AssignNextOrder();
        system.MarkDelivered(2003, 3);

        Assert.That(TextLines.Of(system.DriverReport()), Is.EqualTo(new[] { "Jo 3.0", "Alex 5.0", "Sam 5.0" }));
        Assert.That(system.SearchRating(5.0), Is.EqualTo("Alex has rating 5.0."));
        Assert.That(system.SearchRating(4.0), Is.EqualTo("No driver with rating 4.0."));
        Assert.That(new DeliverySystem().DriverReport(), Is.EqualTo("No drivers."));
    }
}
