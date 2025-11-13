using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_Generic_collections
{
    internal class Order
    {
        static int orderIdCounter = 1;
        private int _orderId;
        private List<MenuItem> _orderItems;
        private int _tableNumber;
        private DateTime _createdTime;
        private TimeSpan? _handledTime;
        public int OrderId
        {
            get { return _orderId; }
        }
        public int TableNumber
        {
            get { return _tableNumber; }
        }
        public List<MenuItem> OrderItems
        {
            get { return _orderItems; }
        }
        public DateTime CreatedTime
        {
            get { return _createdTime; }
        }
        public TimeSpan? HandledDuration
        {
            get { return _handledTime; }
        }
        public Order(List<MenuItem> orderItems, int tableNumber)
        {
            _orderId = orderIdCounter;
            orderIdCounter++;
            _orderItems = orderItems;
            _tableNumber = tableNumber;
            _createdTime = DateTime.Now;
            _handledTime = null;
        }
        //Räknar ut totalpris.
        public decimal GetTotal()
        {
            decimal total = 0;
            foreach (var item in _orderItems)
            {
                total += item.Price;
            }
            return total;
        }
        //En hjälpmetod för att skriva ut en order.
        public void PrintOrder()
        {
            Console.WriteLine($"Order #{_orderId} (Bord {_tableNumber}) - Skapad: {_createdTime:HH:mm:ss}");
            foreach (var item in _orderItems)
            {
                Console.WriteLine($" - {item.Name} ({item.Price:C})");
            }
            Console.WriteLine($"Totalt: {GetTotal():C}");
            if (_handledTime != null)
            {
                Console.WriteLine($"Tid från beställning till hantering: {_handledTime?.TotalSeconds:F1} sekunder...");
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(new string('-',30));
            Console.ResetColor();
        }
        public void MarkHandled()
        {
            _handledTime = DateTime.Now - _createdTime;
        }
        //Retunerar en kort beskrivning av beställningen. :C ändrar till rätt valutaformat.
        public override string ToString()
        {
            return $"Order #{_orderId} (Bord {_tableNumber}) - {GetTotal():C}";
        }
    }
}
