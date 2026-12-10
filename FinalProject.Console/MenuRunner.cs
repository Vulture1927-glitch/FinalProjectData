namespace DeliveryConsole;
using System;
using System.Collections.Generic;
using Classlib;
//Owner: Isaac
//Console menu. Write every line with the TextWriter.
//A null ReadLine result is handled.
//Behavior: Tests/Isaac/ConsoleMenuTests.cs
public class MenuRunner
{
    private readonly TextReader _input;
    private readonly TextWriter _output;

    private PriorityQueue<Order, int> orders =
        new PriorityQueue<Order, int>();

    private DriverQueue drivers = new DriverQueue();

    private Dictionary<int, Order> allOrders =
        new Dictionary<int, Order>();

    private Stack<Order> recentOrders =
        new Stack<Order>();

    private List<Driver> allDrivers =
        new List<Driver>();

    private int currentTime = 720;
    private int nextOrderNumber = 2001;

    public MenuRunner(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public void Run()
    {
        if (_input is null || _output is null)
            throw new ArgumentNullException();

        bool running = true;

        while (running)
        {
            _output.WriteLine("=== Food Delivery ===");
            _output.WriteLine($"(clock: {GetClockTime()})");
            _output.WriteLine("1. Place order");
            _output.WriteLine("2. Driver ready");
            _output.WriteLine("3. Assign next order");
            _output.WriteLine("4. Mark delivered");
            _output.WriteLine("5. Track order");
            _output.WriteLine("6. Cancel last order");
            _output.WriteLine("7. Advance clock");
            _output.WriteLine("8. Driver report");
            _output.WriteLine("0. Exit");

            string choice = _input.ReadLine();

            switch (choice)
            {
                case "1":
                    // Place order
                    break;

                case "2":
                    // Driver ready
                    break;

                case "3":
                    // Assign next order
                    break;

                case "4":
                    // Mark delivered
                    break;

                case "5":
                    // Track order
                    break;

                case "6":
                    // Cancel last order
                    break;

                case "7":
                    // Advance clock
                    break;

                case "8":
                    // Driver report
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    _output.WriteLine("Unknown option.");
                    break;
            }
        }
    }

    private string GetClockTime()
    {
        int hours = (currentTime / 60) % 24;
        int minutes = currentTime % 60;

        return $"{hours:D2}:{minutes:D2}";
    }
}