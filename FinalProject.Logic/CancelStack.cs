using Microsoft.VisualBasic;

namespace Classlib;

//Massimo
//Stack of placed orders. Most recent can be cancelled.
//Do not wrap Stack<T>.
//TryCancel pops only when the top order's Status is "Waiting".

public class CancelStack
{
    private class OrderNode {
        internal Order Order {get; set;}
        internal OrderNode? Next {get; set;}

        internal OrderNode(Order order, OrderNode next) {
            Order = order;
            Next = next;
        }
    }

    private OrderNode? _top;
    private int _count;
    public int Count { get {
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

    public void Push(Order? order) {
        if (order is not null) {
            _count += 1;
            _top = new OrderNode(order, _top);
        } else {
            throw new ArgumentNullException("Attempted to push a null order to CancelStack.");
        }
    }

    public Order Peek() {
        if (IsEmpty) {
            throw new InvalidOperationException("Attempted to peek on an empty cancelstack.");
        } else {
            return _top.Order;
        }
    }

    public bool TryCancel(out Order? cancelled)
    {
        if (IsEmpty || _top.Order.Status != "Waiting") {
            cancelled = null;
            return false;
        } else {
            OrderNode newTop = _top.Next;
            _top.Next = null;
            cancelled = _top.Order;
            _top.Order = null;
            cancelled.Status = "Cancelled";
            _top = newTop;
            GC.Collect();
            _count -= 1;
            return true;
        }
    }

    public CancelStack() {
        _count = 0;
    }
}
