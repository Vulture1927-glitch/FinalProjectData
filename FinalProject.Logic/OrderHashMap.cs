namespace Classlib;

//Owner: Brennan
//Your own hash map from order number to Order. Do not wrap Dictionary.
//Behavior: Tests/Brennan/OrderHashMapTests.cs
public class OrderHashMap
{
    public int Count => throw new NotImplementedException("Tests/Brennan/OrderHashMapTests.cs");

    public void Put(int orderNumber, Order order) => throw new NotImplementedException("Tests/Brennan/OrderHashMapTests.cs");

    public bool TryGet(int orderNumber, out Order? order)
    {
        order = null;
        throw new NotImplementedException("Tests/Brennan/OrderHashMapTests.cs");
    }

    public bool Contains(int orderNumber) => throw new NotImplementedException("Tests/Brennan/OrderHashMapTests.cs");

    public bool Remove(int orderNumber) => throw new NotImplementedException("Tests/Brennan/OrderHashMapTests.cs");
}
