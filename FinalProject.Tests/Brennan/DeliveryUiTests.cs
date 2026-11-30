using UI;

namespace Tests.Brennan;

[Category("Brennan")]
[Category("UI")]
public class DeliveryUiTests
{
    [Test]
    [Description("The page opens at 12:00 with an empty status line.")]
    public void Screen_StartsAtNoonWithNoStatus()
    {
        var page = new DeliveryPageModel();

        Assert.That(page.ClockText, Is.EqualTo("12:00"));
        Assert.That(page.StatusMessage, Is.EqualTo(""));
    }

    [Test]
    [Description("Show these actions, in this order, with no exit item.")]
    public void MenuOptions_AreTheEightDeliveryActions()
    {
        var page = new DeliveryPageModel();

        Assert.That(page.MenuOptions, Is.EqualTo(new[]
        {
            "Place order",
            "Driver ready",
            "Assign next order",
            "Mark delivered",
            "Track order",
            "Cancel last order",
            "Advance clock",
            "Driver report",
        }));
    }

    [Test]
    [Description("Placing a normal order shows the same sentence as the console.")]
    public void PlaceOrder_Standard_ShowsTheGuideSentence()
    {
        var page = new DeliveryPageModel();

        page.PlaceOrder("Ana", "2 tacos, soda", false);

        Assert.That(page.StatusMessage, Is.EqualTo("Order #2001 placed. Deliver by 12:30"));
    }

    [Test]
    [Description("An express order on the page is due at 12:15.")]
    public void PlaceOrder_Express_ShowsTheShorterDeadline()
    {
        var page = new DeliveryPageModel();

        page.PlaceOrder("Ben", "pizza", true);

        Assert.That(page.StatusMessage, Is.EqualTo("Order #2001 placed. Deliver by 12:15"));
    }

    [Test]
    [Description("A blank customer shows an error on the page, and the next real order is still #2001.")]
    public void PlaceOrder_BlankCustomer_DoesNotConsumeANumber()
    {
        var page = new DeliveryPageModel();

        page.PlaceOrder("  ", "tacos", false);
        Assert.That(page.StatusMessage, Is.EqualTo("Customer name is required."));

        page.PlaceOrder("Ana", "tacos", false);
        Assert.That(page.StatusMessage, Is.EqualTo("Order #2001 placed. Deliver by 12:30"));
    }

    [Test]
    [Description("Driver sign-in shows the line position.")]
    public void DriverReady_ShowsThePosition()
    {
        var page = new DeliveryPageModel();

        page.DriverReady("Sam");
        Assert.That(page.StatusMessage, Is.EqualTo("Sam is in line (position 1)"));

        page.DriverReady("Jo");
        Assert.That(page.StatusMessage, Is.EqualTo("Jo is in line (position 2)"));
    }

    [Test]
    [Description("Assign shows which order went to which driver.")]
    public void AssignNext_ShowsTheMatch()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "2 tacos, soda", false);
        page.PlaceOrder("Ben", "pizza", true);
        page.DriverReady("Sam");

        page.AssignNextOrder();

        Assert.That(page.StatusMessage, Is.EqualTo("Order #2002 (Ben, deliver by 12:15) assigned to Sam"));
    }

    [Test]
    [Description("If no driver is waiting, say so, and still assign that order once a driver signs in.")]
    public void AssignNext_NoDriver_KeepsTheOrderOnScreen()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "tacos", false);

        page.AssignNextOrder();
        Assert.That(page.StatusMessage, Is.EqualTo("No driver is waiting."));

        page.DriverReady("Sam");
        page.AssignNextOrder();
        Assert.That(page.StatusMessage, Is.EqualTo("Order #2001 (Ana, deliver by 12:30) assigned to Sam"));
    }

    [Test]
    [Description("Marking a delivery shows the new one-decimal rating.")]
    public void MarkDelivered_ShowsTheRatingSentence()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ben", "pizza", true);
        page.DriverReady("Sam");
        page.AssignNextOrder();

        page.MarkDelivered(2001, 5);

        Assert.That(page.StatusMessage, Is.EqualTo("Delivered. Sam's rating is now 5.0. Sam is back in line."));
    }

    [Test]
    [Description("A bad rating shows an error and does not finish the delivery.")]
    public void MarkDelivered_BadRating_ShowsAnErrorThenAllowsARealRating()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "tacos", false);
        page.DriverReady("Sam");
        page.AssignNextOrder();

        page.MarkDelivered(2001, 9);
        Assert.That(page.StatusMessage, Is.EqualTo("Rating must be from 1 to 5."));

        page.MarkDelivered(2001, 5);
        Assert.That(page.StatusMessage, Is.EqualTo("Delivered. Sam's rating is now 5.0. Sam is back in line."));
    }

    [Test]
    [Description("Track shows the waiting sentence from the topic guide.")]
    public void TrackOrder_ShowsTheWaitingSentence()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "2 tacos, soda", false);

        page.TrackOrder(2001);

        Assert.That(page.StatusMessage, Is.EqualTo("#2001 Ana, 2 tacos, soda, Waiting, deliver by 12:30"));
    }

    [Test]
    [Description("An unknown order number shows a not-found sentence.")]
    public void TrackOrder_Missing_ShowsNotFound()
    {
        var page = new DeliveryPageModel();

        page.TrackOrder(2001);

        Assert.That(page.StatusMessage, Is.EqualTo("Order #2001 was not found."));
    }

    [Test]
    [Description("Cancel shows which order was cancelled.")]
    public void CancelLast_ShowsTheCancelledSentence()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "tacos", false);
        page.PlaceOrder("Ben", "pizza", true);

        page.CancelLastOrder();

        Assert.That(page.StatusMessage, Is.EqualTo("Order #2002 cancelled."));
    }

    [Test]
    [Description("Advancing the clock updates both the clock and the status line.")]
    public void AdvanceClock_UpdatesTheClockText()
    {
        var page = new DeliveryPageModel();

        page.AdvanceClock(15);

        Assert.That(page.ClockText, Is.EqualTo("12:15"));
        Assert.That(page.StatusMessage, Is.EqualTo("Clock is now 12:15"));
    }

    [Test]
    [Description("ShowReport fills the report panel lowest rating first and sets status to \"Driver report ready.\" Search then replaces the status line.")]
    public void Report_ShowsSortedRatings_AndSearchWritesStatus()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("A", "a", false);
        page.PlaceOrder("B", "b", false);
        page.DriverReady("Sam");
        page.DriverReady("Jo");
        page.AssignNextOrder();
        page.MarkDelivered(2001, 5);
        page.AssignNextOrder();
        page.MarkDelivered(2002, 3);

        page.ShowReport();

        Assert.That(TextLines.Of(page.ReportText), Is.EqualTo(new[] { "Jo 3.0", "Sam 5.0" }));
        Assert.That(page.StatusMessage, Is.EqualTo("Driver report ready."));

        page.SearchRating(3.0);
        Assert.That(page.StatusMessage, Is.EqualTo("Jo has rating 3.0."));
    }

    [Test]
    [Description("Each new action replaces the previous status sentence.")]
    public void StatusMessage_ReplacesThePreviousOne()
    {
        var page = new DeliveryPageModel();
        page.PlaceOrder("Ana", "tacos", false);

        page.DriverReady("Sam");

        Assert.That(page.StatusMessage, Is.EqualTo("Sam is in line (position 1)"));
    }
}
