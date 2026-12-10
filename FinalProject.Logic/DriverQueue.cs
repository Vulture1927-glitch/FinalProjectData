using System;
using Classlib;
public class DriverQueue
{
    // Each node stores a driver and a reference to the next node.
    private class DriverNode
    {
        public Driver Value;
        public DriverNode Next;

        public DriverNode(Driver value)
        {
            Value = value;
            Next = null;
        }
    }

    // Keep track of the front and back of the queue.
    private DriverNode front;
    private DriverNode back;

    public int Count { get; private set; } = 0;

    public bool IsEmpty => Count == 0;

    public Driver driverSignedIn(string name)
    {
        return new Driver(name);
    }

    public bool TryEnqueue(Driver driver)
    {
        // Reject null drivers.
        if (driver == null)
            throw new ArgumentNullException(nameof(driver));

        // Reject null, empty, or whitespace-only names.
        if (string.IsNullOrWhiteSpace(driver.Name))
            throw new ArgumentException("Driver name cannot be blank.");

        // Check whether this driver is already waiting.
        DriverNode current = front;

        while (current != null)
        {
            if (string.Equals(current.Value.Name, driver.Name,
                StringComparison.Ordinal))
            {
                return false;
            }

            current = current.Next;
        }

        // Create a new node.
        DriverNode newNode = new DriverNode(driver);

        // If the queue is empty, the new node is both front and back.
        if (IsEmpty)
        {
            front = newNode;
            back = newNode;
        }
        else
        {
            // Otherwise, attach it to the back.
            back.Next = newNode;
            back = newNode;
        }

        Count++;
        return true;
    }

    public Driver Dequeue()
    {
        if (IsEmpty)
            throw new InvalidOperationException("No drivers in queue.");

        Driver removedDriver = front.Value;

        // Move the front pointer to the next node.
        front = front.Next;

        Count--;

        // If the queue is now empty, clear the back pointer too.
        if (IsEmpty)
        {
            back = null;
        }

        return removedDriver;
    }

    public Driver Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("No drivers in queue.");

        return front.Value;
    }

    // 1 is the front of the line. 0 means the driver isn't waiting.
    public int PositionOf(string name)
    {
        DriverNode current = front;
        int position = 1;

        while (current != null)
        {
            if (string.Equals(current.Value.Name, name,
                StringComparison.Ordinal))
            {
                return position;
            }

            current = current.Next;
            position++;
        }

        return 0;
    }
}
