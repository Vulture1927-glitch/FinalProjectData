using System.Collections.Generic;
using System.Reflection;
using Classlib;

namespace Tests.Isaac;

[Category("Isaac")]
[Category("Queue")]
public class DriverQueueTests
{
    [Test]
    [Description("A new driver line has nobody in it.")]
    public void NewQueue_IsEmpty()
    {
        var queue = new DriverQueue();

        Assert.That(queue.IsEmpty, Is.True);
        Assert.That(queue.Count, Is.EqualTo(0));
    }

    [Test]
    [Description("A driver who signs in joins the back, and the count grows.")]
    public void TryEnqueue_AddsToTheBack()
    {
        var queue = new DriverQueue();
        var sam = new Driver { Name = "Sam" };

        Assert.That(queue.TryEnqueue(sam), Is.True);

        Assert.That(queue.IsEmpty, Is.False);
        Assert.That(queue.Count, Is.EqualTo(1));
        Assert.That(queue.Peek(), Is.SameAs(sam));
    }

    [Test]
    [Description("Peek shows who is first without taking them out of the line.")]
    public void Peek_DoesNotRemove()
    {
        var queue = new DriverQueue();
        var sam = new Driver { Name = "Sam" };
        queue.TryEnqueue(sam);

        Assert.That(queue.Peek(), Is.SameAs(sam));
        Assert.That(queue.Peek(), Is.SameAs(sam));
        Assert.That(queue.Count, Is.EqualTo(1));
    }

    [Test]
    [Description("Dequeue takes the driver at the front and leaves the line empty.")]
    public void Dequeue_RemovesTheFrontDriver()
    {
        var queue = new DriverQueue();
        var sam = new Driver { Name = "Sam" };
        queue.TryEnqueue(sam);

        Assert.That(queue.Dequeue(), Is.SameAs(sam));
        Assert.That(queue.IsEmpty, Is.True);
    }

    [Test]
    [Description("Drivers leave in the order they arrived: first in, first out.")]
    public void ThreeDrivers_ComeOutFifo()
    {
        var queue = new DriverQueue();
        var sam = new Driver { Name = "Sam" };
        var jo = new Driver { Name = "Jo" };
        var ria = new Driver { Name = "Ria" };
        queue.TryEnqueue(sam);
        queue.TryEnqueue(jo);
        queue.TryEnqueue(ria);

        Assert.That(queue.Dequeue(), Is.SameAs(sam));
        Assert.That(queue.Dequeue(), Is.SameAs(jo));
        Assert.That(queue.Dequeue(), Is.SameAs(ria));
        Assert.That(queue.IsEmpty, Is.True);
    }

    [Test]
    [Description("Position 1 is the front. The next driver is position 2.")]
    public void PositionOf_CountsFromTheFront()
    {
        var queue = new DriverQueue();
        queue.TryEnqueue(new Driver { Name = "Sam" });
        queue.TryEnqueue(new Driver { Name = "Jo" });
        queue.Dequeue();
        queue.TryEnqueue(new Driver { Name = "Ria" });

        Assert.That(queue.PositionOf("Jo"), Is.EqualTo(1));
        Assert.That(queue.PositionOf("Ria"), Is.EqualTo(2));
    }

    [Test]
    [Description("A name that is not in line has position 0.")]
    public void PositionOf_MissingName_IsZero()
    {
        var queue = new DriverQueue();
        queue.TryEnqueue(new Driver { Name = "Sam" });

        Assert.That(queue.PositionOf("Jo"), Is.EqualTo(0));
    }

    [Test]
    [Description("Sam and sam are different drivers.")]
    public void Names_AreCaseSensitive()
    {
        var queue = new DriverQueue();
        queue.TryEnqueue(new Driver { Name = "Sam" });

        Assert.That(queue.PositionOf("sam"), Is.EqualTo(0));
        Assert.That(queue.TryEnqueue(new Driver { Name = "sam" }), Is.True);
        Assert.That(queue.PositionOf("sam"), Is.EqualTo(2));
    }

    [Test]
    [Description("Peek and Dequeue on an empty line throw InvalidOperationException.")]
    public void EmptyLine_PeekAndDequeue_Throw()
    {
        var queue = new DriverQueue();

        Assert.Throws<InvalidOperationException>(() => queue.Peek());
        Assert.Throws<InvalidOperationException>(() => queue.Dequeue());
    }

    [Test]
    [Description("A name already in line is rejected. After that driver leaves, the name can join again.")]
    public void TryEnqueue_Duplicate_KeepsTheFirstDriver()
    {
        var queue = new DriverQueue();
        var first = new Driver { Name = "Sam" };
        var again = new Driver { Name = "Sam" };

        Assert.That(queue.TryEnqueue(first), Is.True);
        Assert.That(queue.TryEnqueue(again), Is.False);
        Assert.That(queue.Count, Is.EqualTo(1));
        Assert.That(queue.Dequeue(), Is.SameAs(first));
        Assert.That(queue.TryEnqueue(again), Is.True);
        Assert.That(queue.Dequeue(), Is.SameAs(again));
    }

    [Test]
    [Description("A null driver throws ArgumentNullException. A blank or null name throws ArgumentException.")]
    public void TryEnqueue_NullOrBlank_Throws()
    {
        var queue = new DriverQueue();

        Assert.Throws<ArgumentNullException>(() => queue.TryEnqueue(null!));
        Assert.Throws<ArgumentException>(() => queue.TryEnqueue(new Driver { Name = "  " }));
        Assert.Throws<ArgumentException>(() => queue.TryEnqueue(new Driver { Name = null! }));
        Assert.That(queue.IsEmpty, Is.True);
    }

    [Test]
    [Description("Store the line as links. Use a type with Node in its name. Do not use List, Queue, or LinkedList.")]
    public void Storage_IsALinkedNode_NotABuiltInList()
    {
        var fields = typeof(DriverQueue).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        var nested = typeof(DriverQueue).GetNestedTypes(BindingFlags.Public | BindingFlags.NonPublic);
        var hasNode = nested.Any(type => type.Name.Contains("Node"))
            || fields.Any(field => field.FieldType.Name.Contains("Node"));

        Assert.That(hasNode, Is.True, "Add a node type whose name contains \"Node\".");
        Assert.That(fields.Any(field => IsOpenGeneric(field.FieldType, typeof(List<>))), Is.False);
        Assert.That(fields.Any(field => IsOpenGeneric(field.FieldType, typeof(Queue<>))), Is.False);
        Assert.That(fields.Any(field => IsOpenGeneric(field.FieldType, typeof(LinkedList<>))), Is.False);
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
