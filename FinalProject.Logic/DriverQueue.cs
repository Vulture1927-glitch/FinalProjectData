namespace Classlib;

//Owner: Isaac
//Linked-list queue of drivers waiting for a job. Do not wrap Queue<T>, LinkedList<T>, or List<T>.

public class DriverQueue
{
    public int Count => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    public bool IsEmpty => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    public bool TryEnqueue(Driver driver) => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    public Driver Dequeue() => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    public Driver Peek() => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    //1 is the front of the line. 0 means that name is not waiting.
    public int PositionOf(string name) => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");
}
