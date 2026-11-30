using DeliveryConsole;

namespace Tests.Isaac;

[Category("Isaac")]
[Category("Console")]
public class ConsoleMenuTests
{
    [Test]
    [Description("On startup, print the banner, the 12:00 clock, and menu options 1 through 8 plus 0.")]
    public void Startup_PrintsTheBannerClockAndMenu()
    {
        var output = Run("0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("=== Food Delivery ==="));
            Assert.That(output, Does.Contain("(clock: 12:00)"));
            Assert.That(output, Does.Contain("1. Place order"));
            Assert.That(output, Does.Contain("2. Driver ready"));
            Assert.That(output, Does.Contain("3. Assign next order"));
            Assert.That(output, Does.Contain("4. Mark delivered"));
            Assert.That(output, Does.Contain("5. Track order"));
            Assert.That(output, Does.Contain("6. Cancel last order"));
            Assert.That(output, Does.Contain("7. Advance clock"));
            Assert.That(output, Does.Contain("8. Driver report"));
            Assert.That(output, Does.Contain("0. Exit"));
            Assert.That(output, Does.Not.Contain("Unknown option."));
        });
    }

    [Test]
    [Description("Run the topic-guide sample: Ana, express Ben, Sam, assign, rate 5, track 2001.")]
    public void ExampleSession_MatchesTheTopicGuide()
    {
        var output = Run(
            "1", "Ana", "2 tacos, soda", "n",
            "1", "Ben", "pizza", "y",
            "2", "Sam",
            "3",
            "4", "2002", "5",
            "5", "2001",
            "7", "15",
            "8", "",
            "0");

        Assert.Multiple(() =>
        {
            Assert.That(output, Does.Contain("Customer:"));
            Assert.That(output, Does.Contain("Items:"));
            Assert.That(output, Does.Contain("Express? (y/n):"));
            Assert.That(output, Does.Contain("Driver name:"));
            Assert.That(output, Does.Contain("Order number:"));
            Assert.That(output, Does.Contain("Rating for Sam (1-5):"));
            Assert.That(output, Does.Contain("Minutes to move forward:"));
            Assert.That(output, Does.Contain("Search rating (or blank to skip):"));
            Assert.That(output, Does.Contain("Order #2001 placed. Deliver by 12:30"));
            Assert.That(output, Does.Contain("Order #2002 placed. Deliver by 12:15"));
            Assert.That(output, Does.Contain("Sam is in line (position 1)"));
            Assert.That(output, Does.Contain("Order #2002 (Ben, deliver by 12:15) assigned to Sam"));
            Assert.That(output, Does.Contain("Delivered. Sam's rating is now 5.0. Sam is back in line."));
            Assert.That(output, Does.Contain("#2001 Ana, 2 tacos, soda, Waiting, deliver by 12:30"));
            Assert.That(output, Does.Contain("Clock is now 12:15"));
            Assert.That(output, Does.Not.Contain("Sam has rating"));
            Assert.That(output, Does.Not.Contain("No driver with rating"));
        });
    }

    [Test]
    [Description("An unknown menu number prints \"Unknown option.\" and the menu keeps running until 0.")]
    public void UnknownOption_PrintsUnknownOptionAndKeepsGoing()
    {
        var output = Run("9", "0");

        Assert.That(output, Does.Contain("Unknown option."));
        Assert.That(output, Does.Contain("=== Food Delivery ==="));
    }

    [Test]
    [Description("Express accepts y, n, Y, and N. Any other word prints \"Enter y or n.\" and asks again.")]
    public void ExpressAnswer_MustBeYOrN()
    {
        var output = Run(
            "1", "Ana", "tacos", "yes", "n",
            "1", "Ben", "pizza", "Y",
            "0");

        Assert.That(output, Does.Contain("Enter y or n."));
        Assert.That(output, Does.Contain("Order #2001 placed. Deliver by 12:30"));
        Assert.That(output, Does.Contain("Order #2002 placed. Deliver by 12:15"));
    }

    [Test]
    [Description("A blank customer returns to the main menu. The next successful order is still #2001.")]
    public void EmptyCustomer_DoesNotContinueTheQuestion()
    {
        var output = Run(
            "1", "   ",
            "1", "Ana", "tacos", "n",
            "0");

        Assert.That(output, Does.Contain("Customer name is required."));
        Assert.That(output, Does.Contain("Order #2001 placed. Deliver by 12:30"));
        Assert.That(output, Does.Not.Contain("#2002"));
    }

    [Test]
    [Description("Ask for a rating only when the order is out for delivery, and include the driver's name in the prompt.")]
    public void RatingPrompt_IsSkippedWhenTheOrderIsNotOut()
    {
        var skipped = Run(
            "1", "Ana", "tacos", "n",
            "4", "2001",
            "0");

        Assert.That(skipped, Does.Contain("Order #2001 is not out for delivery."));
        Assert.That(skipped, Does.Not.Contain("Rating for"));

        var asked = Run(
            "1", "Ben", "pizza", "y",
            "2", "Sam",
            "3",
            "4", "2001", "5",
            "0");

        Assert.That(asked, Does.Contain("Rating for Sam (1-5):"));
        Assert.That(asked, Does.Contain("Delivered. Sam's rating is now 5.0. Sam is back in line."));
    }

    private static string Run(params string[] lines)
    {
        using var input = new StringReader(string.Join("\n", lines));
        using var output = new StringWriter();
        new MenuRunner(input, output).Run();
        return output.ToString();
    }
}
