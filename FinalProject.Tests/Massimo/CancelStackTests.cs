using Classlib;

namespace Tests.Massimo;


[Category("Massimo")]
[Category("Stack")]
public class CancelStackTests
{
    [Test]
    [Description("A new stack is empty, and cancel does nothing.")]
    public void NewStack_IsEmpty_AndCancelFails()
    {
        var stack = new CancelStack();

        Assert.That(stack.IsEmpty, Is.True);
        Assert.That(stack.Count, Is.EqualTo(0));
        Assert.That(stack.TryCancel(out var cancelled), Is.False);
        Assert.That(cancelled, Is.Null);
    }

    [Test]
    [Description("Peek on an empty stack throws InvalidOperationException.")]
    public void Peek_Empty_Throws()
    {
        var stack = new CancelStack();

        Assert.Throws<InvalidOperationException>(() => stack.Peek());
    }

    [Test]
    [Description("Push refuses a null order.")]
    public void Push_Null_Throws()
    {
        var stack = new CancelStack();

        Assert.Throws<ArgumentNullException>(() => stack.Push(null!));
        Assert.That(stack.IsEmpty, Is.True);
    }

    [Test]
    [Description("Peek shows the top order without popping it or changing its status.")]
    public void Peek_DoesNotPop()
    {
        var stack = new CancelStack();
        var order = Waiting(2001);
        stack.Push(order);

        Assert.That(stack.Peek(), Is.SameAs(order));
        Assert.That(stack.Count, Is.EqualTo(1));
        Assert.That(order.Status, Is.EqualTo("Waiting"));
    }

    [Test]
    [Description("Cancel pops a waiting order and sets its status to Cancelled.")]
    public void TryCancel_WaitingOrder_PopsAndMarksCancelled()
    {
        var stack = new CancelStack();
        var order = Waiting(2001);
        stack.Push(order);

        Assert.That(stack.TryCancel(out var cancelled), Is.True);
        Assert.That(cancelled, Is.SameAs(order));
        Assert.That(order.Status, Is.EqualTo("Cancelled"));
        Assert.That(stack.IsEmpty, Is.True);
    }

    [Test]
    [Description("The most recently pushed waiting order is the one that cancels.")]
    public void TryCancel_TwoOrders_IsLifo()
    {
        var stack = new CancelStack();
        stack.Push(Waiting(2001));
        stack.Push(Waiting(2002));

        Assert.That(stack.TryCancel(out var first), Is.True);
        Assert.That(first!.Number, Is.EqualTo(2002));
        Assert.That(stack.TryCancel(out var second), Is.True);
        Assert.That(second!.Number, Is.EqualTo(2001));
        Assert.That(stack.IsEmpty, Is.True);
    }

    [Test]
    [Description("If the top order is not Waiting, cancel returns false and leaves the stack alone.")]
    public void TryCancel_WhenTopIsNotWaiting_LeavesTheStackAlone()
    {
        var stack = new CancelStack();
        var older = Waiting(2001);
        var assigned = new Order { Number = 2002, Status = "Out for delivery" };
        stack.Push(older);
        stack.Push(assigned);

        Assert.That(stack.TryCancel(out var cancelled), Is.False);
        Assert.That(cancelled, Is.Null);
        Assert.That(assigned.Status, Is.EqualTo("Out for delivery"));
        Assert.That(older.Status, Is.EqualTo("Waiting"));
        Assert.That(stack.Peek(), Is.SameAs(assigned));
        Assert.That(stack.Count, Is.EqualTo(2));
    }

    [Test]
    [Description("A failed cancel does not block a newer waiting order pushed afterward.")]
    public void TryCancel_AfterAFailedCancel_CanStillCancelANewerWaitingOrder()
    {
        var stack = new CancelStack();
        var assigned = new Order { Number = 2002, Status = "Out for delivery" };
        stack.Push(assigned);
        var newer = Waiting(2003);
        stack.Push(newer);

        Assert.That(stack.TryCancel(out var cancelled), Is.True);
        Assert.That(cancelled, Is.SameAs(newer));
        Assert.That(newer.Status, Is.EqualTo("Cancelled"));
        Assert.That(stack.Peek(), Is.SameAs(assigned));
    }

    private static Order Waiting(int number) => new()
    {
        Number = number,
        Status = "Waiting",
    };
}
