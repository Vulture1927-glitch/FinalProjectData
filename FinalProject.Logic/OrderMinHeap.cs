using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Xml;

namespace Classlib;

//Owner: Massimo
//Min heap of orders. Soonest Deadline is the root. Handle what happens if there is a Tie.
//Do not use the built-in PriorityQueue.
//RemoveMin must skip orders whose Status is "Cancelled". 

public class OrderMinHeap
{
    private class OrderMinHeapPriority {
        internal Order Order {get; set;}
        internal int Priority {get; set;}
        internal OrderMinHeapPriority? NextItem {get; set;}

        public OrderMinHeapPriority(Order order, int priority, OrderMinHeapPriority? nextItem = null) {
            Order = order;
            Priority = priority;
            NextItem = nextItem;
        }
    }

    private OrderMinHeapPriority? _top;
    private OrderMinHeapPriority? _bottom;

    private int _count;
    public int Count {get {
            return _count;
        }
    }

    public bool IsEmpty { get {
            if (_count == 0) {
                return true;
            } else {
                return false;
            }
        }
    }

    public void Insert(Order order) {
        if (order is null) {
            throw new ArgumentNullException("Attempted to instert a null argument to the minHeap.");
        }
        OrderMinHeapPriority orderNode = new OrderMinHeapPriority(order, order.Deadline);
        if (_top is not null) { 
            OrderMinHeapPriority item = _top;
            if (item.Priority > orderNode.Priority || (item.Priority == orderNode.Priority && item.Order.Number > order.Number)) {
                _top = orderNode;
                orderNode.NextItem = item;
                _count += 1;
            } else {
                while (item.NextItem is not null) {
                    if (item.NextItem.Priority > orderNode.Priority || (item.NextItem.Priority == orderNode.Priority && item.NextItem.Order.Number > order.Number)) {
                        OrderMinHeapPriority next = item.NextItem;
                        item.NextItem = orderNode;
                        orderNode.NextItem = next;
                        _count += 1;
                        break;
                    }
                    item = item.NextItem;
                    if (item.NextItem is null) {
                        _count += 1;
                        item.NextItem = orderNode;
                        _bottom = orderNode;
                    }
                } 
            }
        } else {
            _count += 1;
            _top = orderNode;
            _bottom = orderNode;
        }
    }

    public Order Peek() {
        if (IsEmpty) {
            throw new InvalidOperationException("Attempted to peek an empty MinHeap");
        } else {
            return _top.Order;
        }
    }

    public Order RemoveMin() {
        if (_top is null) {
            throw new InvalidOperationException("Attempted to remove an object from an empty minheap");
        }
        OrderMinHeapPriority item = _top;
        Order? returnValue = null;
        if (item.NextItem is null) {
            returnValue = _top.Order;
            _top.Order = null;
            _top = null;
            _bottom = null;
            _count -= 1;
            return returnValue;
        } else if (item.Order.Status != "Cancelled") {
            returnValue = _top.Order;
            OrderMinHeapPriority next = item.NextItem;
            item.NextItem = null;
            _top = next;
            item.Order = null;
            return returnValue;

        }
        while (item!.NextItem != _bottom) {
            item = item.NextItem!;
            if (item.Order.Status != "Cancelled") {
                returnValue = _top.Order;
                OrderMinHeapPriority next = item.NextItem;
                item.NextItem = null;
                _top = next;
                item.Order = null;
                return returnValue;
            }
        }
        throw new UnreachableException();
    }

    public OrderMinHeap() {
        _count = 0;
    }

    
}
