namespace UI;

// Owner: Brennan
// Blazor screen model. The page should call this instead of talking to the structures itself.
// Use Classlib.DeliverySystem so the sentences match the console.
// Behavior: Tests/Brennan/DeliveryUiTests.cs
public class DeliveryPageModel
{
    public string ClockText => throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public string StatusMessage => throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public string ReportText => throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public IReadOnlyList<string> MenuOptions => throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void PlaceOrder(string customer, string items, bool isExpress) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void DriverReady(string driverName) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void AssignNextOrder() =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void MarkDelivered(int orderNumber, int rating) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void TrackOrder(int orderNumber) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void CancelLastOrder() =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void AdvanceClock(int minutes) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    // ReportText is the sorted driver lines. StatusMessage becomes "Driver report ready."
    public void ShowReport() =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");

    public void SearchRating(double rating) =>
        throw new NotImplementedException("Owner Brennan. Tests/Brennan/DeliveryUiTests.cs");
}
