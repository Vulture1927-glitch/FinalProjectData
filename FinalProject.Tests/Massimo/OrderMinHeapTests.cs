using Classlib;

namespace Tests.Massimo;

[Category("Massimo")]
[Category("MinHeap")]
public class OrderMinHeapTests
{
    [Test]
    [Description("A new heap has no orders.")]
    public void NewHeap_IsEmpty()
    {
        var heap = new OrderMinHeap();

        Assert.That(heap.IsEmpty, Is.True);
        Assert.That(heap.Count, Is.EqualTo(0));
    }

    [Test]
    [Description("Insert refuses a null order.")]
    public void Insert_Null_Throws()
    {
        var heap = new OrderMinHeap();

        Assert.Throws<ArgumentNullException>(() => heap.Insert(null!));
        Assert.That(heap.IsEmpty, Is.True);
    }

    [Test]
    [Description("Peek on an empty heap throws InvalidOperationException.")]
    public void Peek_Empty_Throws()
    {
        var heap = new OrderMinHeap();

        Assert.Throws<InvalidOperationException>(() => heap.Peek());
    }

    [Test]
    [Description("RemoveMin on an empty heap throws InvalidOperationException.")]
    public void RemoveMin_Empty_Throws()
    {
        var heap = new OrderMinHeap();

        Assert.Throws<InvalidOperationException>(() => heap.RemoveMin());
    }

    [Test]
    [Description("Peek returns the only order and leaves it in the heap.")]
    public void InsertOne_PeekDoesNotRemove()
    {
        var heap = new OrderMinHeap();
        var order = Order(2001, deadline: 30);

        heap.Insert(order);

        Assert.That(heap.Peek(), Is.SameAs(order));
        Assert.That(heap.Peek(), Is.SameAs(order));
        Assert.That(heap.Count, Is.EqualTo(1));
    }

    [Test]
    [Description("RemoveMin returns that only order and leaves the heap empty.")]
    public void RemoveMin_ReturnsThatOnlyOrder()
    {
        var heap = new OrderMinHeap();
        var order = Order(2001, deadline: 30);
        heap.Insert(order);

        Assert.That(heap.RemoveMin(), Is.SameAs(order));
        Assert.That(heap.IsEmpty, Is.True);
    }

    [Test]
    [Description("RemoveMin always returns the soonest deadline, no matter the insert order.")]
    public void RemoveMin_AlwaysReturnsTheSoonestDeadline()
    {
        var heap = new OrderMinHeap();
        heap.Insert(Order(1, deadline: 50));
        heap.Insert(Order(2, deadline: 10));
        heap.Insert(Order(3, deadline: 40));
        heap.Insert(Order(4, deadline: 20));
        heap.Insert(Order(5, deadline: 30));

        Assert.That(Numbers(heap), Is.EqualTo(new[] { 2, 4, 5, 3, 1 }));
    }

    [Test]
    [Description("The same deadline is broken by the smaller order number.")]
    public void EqualDeadlines_SmallerOrderNumberComesOutFirst()
    {
        var heap = new OrderMinHeap();
        heap.Insert(Order(30, deadline: 100));
        heap.Insert(Order(10, deadline: 100));
        heap.Insert(Order(20, deadline: 100));

        Assert.That(Numbers(heap), Is.EqualTo(new[] { 10, 20, 30 }));
    }

    [Test]
    [Description("A sooner deadline still beats a smaller order number.")]
    public void SoonerDeadline_BeatsASmallerOrderNumber()
    {
        var heap = new OrderMinHeap();
        heap.Insert(Order(1, deadline: 40));
        heap.Insert(Order(9, deadline: 15));

        Assert.That(heap.RemoveMin().Number, Is.EqualTo(9));
    }

    [Test]
    [Description("Peek still sees a cancelled root. It does not remove anything.")]
    public void Peek_ReturnsTheRootEvenAfterItIsMarkedCancelled()
    {
        var heap = new OrderMinHeap();
        var early = Order(2002, deadline: 15);
        heap.Insert(early);
        heap.Insert(Order(2001, deadline: 30));
        early.Status = "Cancelled";

        Assert.That(heap.Peek(), Is.SameAs(early));
        Assert.That(heap.Count, Is.EqualTo(2));
    }

    [Test]
    [Description("RemoveMin skips cancelled orders and returns the soonest order that is still waiting.")]
    public void RemoveMin_SkipsCancelledOrders()
    {
        var heap = new OrderMinHeap();
        var early = Order(2002, deadline: 15);
        var middle = Order(2003, deadline: 20);
        var later = Order(2001, deadline: 30);
        heap.Insert(later);
        heap.Insert(early);
        heap.Insert(middle);
        early.Status = "Cancelled";

        Assert.That(heap.RemoveMin(), Is.SameAs(middle));
        Assert.That(heap.RemoveMin(), Is.SameAs(later));
        Assert.That(heap.IsEmpty, Is.True);
    }

    [Test]
    [Description("A cancelled order buried in the middle never comes out.")]
    public void CancelledOrderInTheMiddle_IsNeverReturned()
    {
        var heap = new OrderMinHeap();
        var middle = Order(2, deadline: 20);
        heap.Insert(Order(1, deadline: 10));
        heap.Insert(middle);
        heap.Insert(Order(3, deadline: 30));
        middle.Status = "Cancelled";

        Assert.That(Numbers(heap), Is.EqualTo(new[] { 1, 3 }));
    }

    [Test]
    [Description("If every remaining order is cancelled, RemoveMin throws and the heap is empty afterward.")]
    public void RemoveMin_WhenOnlyCancelledOrdersRemain_ThrowsAndEmpties()
    {
        var heap = new OrderMinHeap();
        var order = Order(2001, deadline: 15);
        heap.Insert(order);
        order.Status = "Cancelled";

        Assert.Throws<InvalidOperationException>(() => heap.RemoveMin());
        Assert.That(heap.IsEmpty, Is.True);
        Assert.That(heap.Count, Is.EqualTo(0));
    }

    private static Order Order(int number, int deadline) => new()
    {
        Number = number,
        Deadline = deadline,
        Status = "Waiting",
    };

    private static int[] Numbers(OrderMinHeap heap)
    {
        var numbers = new List<int>();
        while (!heap.IsEmpty)
            numbers.Add(heap.RemoveMin().Number);

        return numbers.ToArray();
    }
}
