namespace Classlib;

//Massimo
//Stack of placed orders. Most recent can be cancelled.
//Do not wrap Stack<T>.
//TryCancel pops only when the top order's Status is "Waiting".

public class CancelStack
{
    public int Count => throw new NotImplementedException("Tests/Massimo/CancelStackTests.cs");

    public bool IsEmpty => throw new NotImplementedException("Tests/Massimo/CancelStackTests.cs");

    public void Push(Order order) => throw new NotImplementedException("Tests/Massimo/CancelStackTests.cs");

    public Order Peek() => throw new NotImplementedException("Tests/Massimo/CancelStackTests.cs");

    public bool TryCancel(out Order? cancelled)
    {
        cancelled = null;
        throw new NotImplementedException("Tests/Massimo/CancelStackTests.cs");
    }
}
