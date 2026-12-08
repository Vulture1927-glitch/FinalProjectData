using Classlib;

namespace Tests.Massimo;

//Compare ratings with ==. Return the leftmost match, or -1.
[Category("Massimo")]
[Category("BinarySearch")]
public class BinarySearchTests
{
    [Test]
    [Description("A null array throws ArgumentNullException.")]
    public void NullArray_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => DriverSort.BinarySearch(null!, 5));
    }

    [Test]
    [Description("An empty array returns -1.")]
    public void Empty_ReturnsNegativeOne()
    {
        Assert.That(DriverSort.BinarySearch([], 5), Is.EqualTo(-1));
    }

    [Test]
    [Description("The only driver is index 0 when the rating matches, and -1 when it does not.")]
    public void FindsTheOnlyDriver()
    {
        var drivers = Sorted(("Sam", 4));

        Assert.That(DriverSort.BinarySearch(drivers, 4), Is.EqualTo(0));
        Assert.That(DriverSort.BinarySearch(drivers, 5), Is.EqualTo(-1));
    }

    [Test]
    [Description("A rating at the start, middle, or end is found at that index.")]
    public void FindsFirstMiddleAndLast()
    {
        var drivers = Sorted(("A", 1), ("B", 3), ("C", 5), ("D", 7), ("E", 9));

        Assert.That(DriverSort.BinarySearch(drivers, 1), Is.EqualTo(0));
        Assert.That(DriverSort.BinarySearch(drivers, 5), Is.EqualTo(2));
        Assert.That(DriverSort.BinarySearch(drivers, 9), Is.EqualTo(4));
    }

    [Test]
    [Description("A rating below, between, or above the stored ratings returns -1.")]
    public void MissingRating_ReturnsNegativeOne()
    {
        var drivers = Sorted(("A", 1), ("B", 5), ("C", 9));

        Assert.That(DriverSort.BinarySearch(drivers, 0), Is.EqualTo(-1));
        Assert.That(DriverSort.BinarySearch(drivers, 4), Is.EqualTo(-1));
        Assert.That(DriverSort.BinarySearch(drivers, 10), Is.EqualTo(-1));
    }

    [Test]
    [Description("Several drivers can share a rating. Return the leftmost index.")]
    public void DuplicateRatings_ReturnTheLeftmostIndex()
    {
        var drivers = Sorted(("A", 1), ("B", 5), ("C", 5), ("D", 5), ("E", 9));

        Assert.That(DriverSort.BinarySearch(drivers, 5), Is.EqualTo(1));
        Assert.That(drivers[1].Name, Is.EqualTo("B"));
    }

    [Test]
    [Description("Quick sort sorts a list properly.")]
    public void AfterQuickSort_DriversIsSortedProperly()
    {
        var drivers = new[]
        {
            new Driver("Ana") { Rating = 1 },
            new Driver("Cal") { Rating = 3 },
            new Driver("Bo") { Rating = 2 },
            new Driver("Dan") { Rating = 4 },
            new Driver("Frank") { Rating = 6 },
            new Driver("Emma") { Rating = 5 },
        };

        drivers = DriverSort.QuickSort(drivers);
        Assert.That(drivers[0].Name, Is.EqualTo("Ana"));
        Assert.That(drivers[1].Name, Is.EqualTo("Bo"));
        Assert.That(drivers[2].Name, Is.EqualTo("Cal"));
        Assert.That(drivers[3].Name, Is.EqualTo("Dan"));
        Assert.That(drivers[4].Name, Is.EqualTo("Emma"));
        Assert.That(drivers[5].Name, Is.EqualTo("Frank"));
    }

    [Test]
    [Description("After quick sort, the leftmost driver with that rating is the alphabetically first one.")]
    public void AfterQuickSort_LeftmostIsTheAlphabeticalName()
    {
        Driver[] drivers = new Driver[] {
            new Driver("Cal") { Rating = 5 },
            new Driver("Ana") { Rating = 5 },
            new Driver("Bo") { Rating = 1 },
        };

        Driver[] sortedDrivers = DriverSort.QuickSort(drivers);
        int index = DriverSort.BinarySearch(sortedDrivers, 5);

        Assert.That(index, Is.EqualTo(1));
        Assert.That(sortedDrivers[index].Name, Is.EqualTo("Ana"));
    }

    [Test]
    [Description("Searching does not change the array.")]
    public void Search_DoesNotReorder()
    {
        var drivers = Sorted(("Ana", 1), ("Bo", 5));

        DriverSort.BinarySearch(drivers, 5);

        Assert.That(drivers.Select(driver => driver.Name), Is.EqualTo(new[] { "Ana", "Bo" }));
    }

    private static Driver[] Sorted(params (string Name, double Rating)[] rows) =>
        rows.Select(row => new Driver { Name = row.Name, Rating = row.Rating }).ToArray();
}
