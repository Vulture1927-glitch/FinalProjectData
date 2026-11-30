using System.Collections.Generic;
using System.Reflection;
using Classlib;

namespace Tests.Brennan;


[Category("Brennan")]
[Category("HashMap")]
public class OrderHashMapTests
{
    [Test]
    [Description("A new map stores nothing.")]
    public void NewMap_IsEmpty()
    {
        var map = new OrderHashMap();

        Assert.That(map.Count, Is.EqualTo(0));
        Assert.That(map.Contains(2001), Is.False);
    }

    [Test]
    [Description("Put then TryGet returns the same order object.")]
    public void Put_ThenTryGet_ReturnsTheSameOrder()
    {
        var map = new OrderHashMap();
        var order = new Order { Number = 2001, Customer = "Ana" };

        map.Put(2001, order);

        Assert.That(map.TryGet(2001, out var found), Is.True);
        Assert.That(found, Is.SameAs(order));
    }

    [Test]
    [Description("A missing number is not found, and the out value is null.")]
    public void TryGet_MissingKey_IsFalse()
    {
        var map = new OrderHashMap();
        map.Put(2001, new Order { Number = 2001 });

        Assert.That(map.TryGet(2002, out var found), Is.False);
        Assert.That(found, Is.Null);
    }

    [Test]
    [Description("TryGet does not remove the order.")]
    public void TryGet_DoesNotRemove()
    {
        var map = new OrderHashMap();
        map.Put(2001, new Order { Number = 2001 });

        map.TryGet(2001, out _);

        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.Contains(2001), Is.True);
    }

    [Test]
    [Description("Contains follows put and remove.")]
    public void Contains_ReflectsPutAndRemove()
    {
        var map = new OrderHashMap();
        map.Put(2001, new Order { Number = 2001 });

        Assert.That(map.Contains(2001), Is.True);
        Assert.That(map.Remove(2001), Is.True);
        Assert.That(map.Contains(2001), Is.False);
    }

    [Test]
    [Description("Putting the same number again replaces the order and does not grow the count.")]
    public void Put_SameKey_ReplacesWithoutGrowing()
    {
        var map = new OrderHashMap();
        var first = new Order { Number = 2001, Status = "Waiting" };
        var second = new Order { Number = 2001, Status = "Delivered" };
        map.Put(2001, first);

        map.Put(2001, second);

        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.TryGet(2001, out var found), Is.True);
        Assert.That(found, Is.SameAs(second));
    }

    [Test]
    [Description("Different order numbers do not overwrite each other.")]
    public void Put_DifferentKeys_DoNotOverwriteEachOther()
    {
        var map = new OrderHashMap();
        var ana = new Order { Number = 2001, Customer = "Ana" };
        var ben = new Order { Number = 2002, Customer = "Ben" };
        map.Put(2001, ana);
        map.Put(2002, ben);

        Assert.That(map.Count, Is.EqualTo(2));
        Assert.That(map.TryGet(2001, out var first), Is.True);
        Assert.That(first, Is.SameAs(ana));
        Assert.That(map.TryGet(2002, out var second), Is.True);
        Assert.That(second, Is.SameAs(ben));
    }

    [Test]
    [Description("Removing a number that is not in the map returns false.")]
    public void Remove_MissingKey_IsFalse()
    {
        var map = new OrderHashMap();

        Assert.That(map.Remove(2001), Is.False);
        Assert.That(map.Count, Is.EqualTo(0));
    }

    [Test]
    [Description("A null order throws ArgumentNullException and is not stored.")]
    public void Put_NullOrder_Throws()
    {
        var map = new OrderHashMap();

        Assert.Throws<ArgumentNullException>(() => map.Put(2001, null!));
        Assert.That(map.Count, Is.EqualTo(0));
    }

    [Test]
    [Description("The map stores the order object, so a later status change is visible.")]
    public void ChangingTheOrder_IsVisibleThroughTryGet()
    {
        var map = new OrderHashMap();
        var order = new Order { Number = 2001, Status = "Waiting" };
        map.Put(2001, order);

        order.Status = "Out for delivery";

        Assert.That(map.TryGet(2001, out var found), Is.True);
        Assert.That(found!.Status, Is.EqualTo("Out for delivery"));
    }

    [Test]
    [Description("The key is the number passed to Put, even if Order.Number is different.")]
    public void TheKeyIsTheNumberPassedIn()
    {
        var map = new OrderHashMap();
        var order = new Order { Number = 5, Customer = "Ana" };

        map.Put(2001, order);

        Assert.That(map.Contains(2001), Is.True);
        Assert.That(map.Contains(5), Is.False);
    }

    [Test]
    [Description("Removing one key leaves the keys on either side of it.")]
    public void Remove_OneKey_LeavesTheOthers()
    {
        var map = new OrderHashMap();
        map.Put(1, new Order { Number = 1 });
        map.Put(2, new Order { Number = 2 });
        map.Put(3, new Order { Number = 3 });

        Assert.That(map.Remove(2), Is.True);

        Assert.That(map.Count, Is.EqualTo(2));
        Assert.That(map.Contains(1), Is.True);
        Assert.That(map.Contains(2), Is.False);
        Assert.That(map.Contains(3), Is.True);
    }

    [Test]
    [Description("A removed key can be stored again.")]
    public void Put_AfterRemove_CanReuseTheKey()
    {
        var map = new OrderHashMap();
        map.Put(2001, new Order { Number = 2001, Customer = "Ana" });
        map.Remove(2001);
        var replacement = new Order { Number = 2001, Customer = "Ben" };

        map.Put(2001, replacement);

        Assert.That(map.Count, Is.EqualTo(1));
        Assert.That(map.TryGet(2001, out var found), Is.True);
        Assert.That(found, Is.SameAs(replacement));
    }

    [Test]
    [Description("Removing the last key leaves a count of 0.")]
    public void Remove_LastItem_LeavesTheMapEmpty()
    {
        var map = new OrderHashMap();
        map.Put(2001, new Order { Number = 2001 });

        map.Remove(2001);

        Assert.That(map.Count, Is.EqualTo(0));
        Assert.That(map.TryGet(2001, out var found), Is.False);
        Assert.That(found, Is.Null);
    }

    [Test]
    [Description("Count matches how many different keys are stored, including after a replace.")]
    public void Count_MatchesHowManyKeysAreStored()
    {
        var map = new OrderHashMap();
        map.Put(10, new Order());
        map.Put(20, new Order());
        map.Put(30, new Order());
        map.Put(20, new Order());

        Assert.That(map.Count, Is.EqualTo(3));
    }

    [Test]
    [Description("Forty orders must all still be found. Grow the bucket array when it fills up.")]
    public void Put_FortyOrders_EachCanBeRetrieved()
    {
        var map = new OrderHashMap();
        var orders = new Order[40];
        for (var number = 1; number <= orders.Length; number++)
        {
            orders[number - 1] = new Order { Number = number, Customer = "C" + number };
            map.Put(number, orders[number - 1]);
        }

        Assert.That(map.Count, Is.EqualTo(40));
        for (var number = 1; number <= orders.Length; number++)
        {
            Assert.That(map.TryGet(number, out var found), Is.True);
            Assert.That(found, Is.SameAs(orders[number - 1]));
        }
    }

    [Test]
    [Description("All four statuses can be stored and read back.")]
    public void Put_StoresEachStatus()
    {
        var map = new OrderHashMap();
        var statuses = new[] { "Waiting", "Out for delivery", "Delivered", "Cancelled" };
        for (var i = 0; i < statuses.Length; i++)
            map.Put(2001 + i, new Order { Number = 2001 + i, Status = statuses[i] });

        for (var i = 0; i < statuses.Length; i++)
        {
            Assert.That(map.TryGet(2001 + i, out var found), Is.True);
            Assert.That(found!.Status, Is.EqualTo(statuses[i]));
        }
    }

    [Test]
    [Description("Use an array of buckets. Do not inherit or store a Dictionary.")]
    public void BucketsAreAnArray_NotADictionary()
    {
        var fields = typeof(OrderHashMap).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        Assert.That(InheritsOpenGeneric(typeof(OrderHashMap), typeof(Dictionary<,>)), Is.False);
        Assert.That(fields.Any(field => IsOpenGeneric(field.FieldType, typeof(Dictionary<,>))), Is.False);
        Assert.That(fields.Any(field => field.FieldType.IsArray), Is.True, "Store buckets in an array.");
    }

    private static bool InheritsOpenGeneric(Type type, Type generic)
    {
        for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == generic)
                return true;
        }

        return false;
    }

    private static bool IsOpenGeneric(Type type, Type generic)
    {
        for (var current = type; current is not null && current != typeof(object); current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == generic)
                return true;
        }

        return false;
    }
}
