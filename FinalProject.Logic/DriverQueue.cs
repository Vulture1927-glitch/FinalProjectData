namespace Classlib;

//Owner: Isaac
//Linked-list queue of drivers waiting for a job. Do not wrap Queue<T>, LinkedList<T>, or List<T>.

public class DriverQueue
{
    Queue<Driver> driversMasterQueue = new Queue<Driver>();
    public int Count => driversMasterQueue.Count;

    public bool IsEmpty => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

    public Driver driverSignedIn(string name)
    {
        return new Driver(name);
    }

    public bool TryEnqueue(Driver driver) {
    //     driver.Name == driverSignedIn(driver.Name).Name &&
    //     driver.Rating == driverSignedIn(driver.Name).Rating &&
    //     driver.Deliveries == driverSignedIn(driver.Name).Deliveries &&
    //     driversMasterQueue.Enqueue(driver);
        throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");
    }


    public Driver Dequeue()
    {
    if (driversMasterQueue.Count > 0)
        {
            return driversMasterQueue.Dequeue();
        }
        else
        {
            throw new InvalidOperationException("No drivers in queue.");
        }
    }   

    public Driver Peek() 
    {
        if (driversMasterQueue.Count > 0)
            {
                return driversMasterQueue.Peek();
            }
            else
            {
                throw new InvalidOperationException("No drivers in queue.");
            }
            
    }
    //1 is the front of the line. 0 means that name is not waiting.
    public int PositionOf(string name) => throw new NotImplementedException("Tests/Isaac/DriverQueueTests.cs");

}
