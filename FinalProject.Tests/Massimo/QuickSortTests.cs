using Classlib;
using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace Tests.Massimo;

// Quicksort
[Category("Massimo")]
[Category("QuickSort")]
public class QuickSortTests
{
    [Test]
    [Description("A null array throws ArgumentNullException.")]
    public void NullArray_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => DriverSort.QuickSort(null!));
    }

    [Test]
    [Description("A null driver inside the array throws ArgumentException.")]
    public void NullEntry_Throws()
    {
        Assert.Throws<ArgumentException>(() => DriverSort.QuickSort([null!]));
    }

    [Test]
    [Description("An empty array and a one-driver array stay as they are.")]
    public void EmptyAndSingle_StayAsTheyAre()
    {
        Assert.DoesNotThrow(() => DriverSort.QuickSort([]));

        var only = new[] { Driver("Sam", 4) };
        DriverSort.QuickSort(only);

        Assert.That(only[0].Name, Is.EqualTo("Sam"));
        Assert.That(only[0].Rating, Is.EqualTo(4));
    }

    [Test]
    [Description("Ratings come out lowest to highest.")]
    public void ReversedRatings_EndLowToHigh()
    {
        var drivers = new[]
        {
            Driver("A", 5),
            Driver("B", 4),
            Driver("C", 3),
            Driver("D", 2),
            Driver("E", 1),
        };

        var sorted = DriverSort.QuickSort(drivers);

        Assert.That(sorted.Select(s => s.Name), Is.EqualTo(new[] { "E", "D", "C", "B", "A" }));
    }

    [Test]
    [Description("Equal ratings are broken by name, A to Z, using ordinal comparison.")]
    public void EqualRatings_AreBrokenByName()
    {
        var drivers = new[]
        {
            Driver("Cy", 1),
            Driver("Bob", 3),
            Driver("Ann", 3),
        };

        var sorted = DriverSort.QuickSort(drivers);

        Assert.That(sorted.Select(s => s.Name), Is.EqualTo(new[] { "Cy", "Ann", "Bob" }));
    }

    [Test]
    [Description("A mixed list sorts by rating first and by name inside the same rating.")]
    public void MixedDrivers_SortByRatingThenName()
    {
        var drivers = new[]
        {
            Driver("Mia", 4),
            Driver("Zoe", 1),
            Driver("Ana", 4),
            Driver("Bo", 2),
            Driver("Cal", 9),
            Driver("Dee", 2),
        };

        var sorted = DriverSort.QuickSort(drivers);

        Assert.That(sorted.Select(s => s.Name), Is.EqualTo(new[] { "Zoe", "Bo", "Dee", "Ana", "Mia", "Cal" }));
    }

    [Test]
    [Description("Sort reorders the same driver objects. It does not copy them or change their ratings.")]
    public void Sort_ReordersTheSameObjects()
    {
        var mia = Driver("Mia", 4);
        var zoe = Driver("Zoe", 1);
        var drivers = new[] { mia, zoe };

        var sorted = DriverSort.QuickSort(drivers);

        Assert.That(sorted[0], Is.SameAs(zoe));
        Assert.That(sorted[1], Is.SameAs(mia));
        Assert.That(mia.Rating, Is.EqualTo(4));
        Assert.That(zoe.Rating, Is.EqualTo(1));
    }

    [Test]
    [Description("A list that is already in order stays in that order.")]
    public void AlreadySorted_StaysInOrder()
    {
        var drivers = new[]
        {
            Driver("Ana", 1),
            Driver("Bo", 2),
            Driver("Cal", 3),
        };

        var sorted = DriverSort.QuickSort(drivers);

        Assert.That(sorted.Select(s => s.Name), Is.EqualTo(new[] { "Ana", "Bo", "Cal" }));
    }

    private static Driver Driver(string name, double rating) => new()
    {
        Name = name,
        Rating = rating,
    };
}
