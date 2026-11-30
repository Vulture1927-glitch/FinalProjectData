namespace Classlib;

//Owner: Massimo
//Min heap of orders. Soonest Deadline is the root. Handle what happens if there is a Tie.
//Do not use the built-in PriorityQueue.
//RemoveMin must skip orders whose Status is "Cancelled".

public class OrderMinHeap
{
    public int Count => throw new NotImplementedException("Tests/Massimo/OrderMinHeapTests.cs");

    public bool IsEmpty => throw new NotImplementedException("Tests/Massimo/OrderMinHeapTests.cs");

    public void Insert(Order order) => throw new NotImplementedException("Tests/Massimo/OrderMinHeapTests.cs");

    public Order Peek() => throw new NotImplementedException("Tests/Massimo/OrderMinHeapTests.cs");

    public Order RemoveMin() => throw new NotImplementedException("Tests/Massimo/OrderMinHeapTests.cs");
}
