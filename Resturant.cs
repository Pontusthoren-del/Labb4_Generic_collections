using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Labb4_Generic_collections
{
    internal class Resturant
    {
        private List<MenuItem> _menu;
        private Queue<Order> _orders;

        public Resturant()
        {
            _menu = new List<MenuItem>();
            _orders = new Queue<Order>();
        }
        //Lägger till en ny maträtt i menyn.
        public void AddToMenu(MenuItem menuitem)
        {
            _menu.Add(menuitem);
            Console.WriteLine($"Maträtten {menuitem} har lagts till i menyn.");
        }
        //Skriver ut alla maträtter i menyn.
        public void ShowMenu()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\t===MENY===");
            Console.ResetColor();
            if (_menu.Count == 0)
            {
                Console.WriteLine("Menyn är tom...");
            }
            foreach (var item in _menu)
            {
                Console.WriteLine(item);
            }
            Console.ReadKey();
        }
        //Lägger till en ny beställning i kön.
        public void CreateOrder(Order order)
        {
            _orders.Enqueue(order);
            Console.WriteLine($"Beställningen #{order.OrderId} har lagts till i kön.");
        }
        //Hantar eller tar bort den första beställningen i kön.
        public void HandleOrder()
        {
            if (_orders.Count > 0)
            {
                Order handleOrder = _orders.Dequeue();
                //Beräknar tiden från skapande till hantering.
                handleOrder.MarkHandled();
                Console.WriteLine($"Beställningen #{handleOrder.OrderId} hanteras nu.\n");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(new string('-', 30));
                Console.ResetColor();
                handleOrder.PrintOrder();
                Console.WriteLine($"\nTid sedan beställning: {handleOrder.HandledDuration?.TotalSeconds:F1} sekunder...");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(new string('-', 30));
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Inga beställningar att hantera.");
            }
        }

        //Skriver ut alla beställningar i kön.
        public void ShowOrders()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\t===AKTUELLA BESTÄLLINGAR===");
            Console.ResetColor();
            if (_orders.Count == 0)
            {
                Console.WriteLine("Inga beställningar i kön.");
            }
            foreach (var order in _orders)
            {
                order.PrintOrder();
            }
        }
        //Skriver ut beställningen som är näst i kö.
        public void ShowNextOrder()
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\t===NÄSTA BESTÄLLNING===");
            Console.ResetColor();
            if (_orders.Count == 0)
            {
                Console.WriteLine("Inga beställningar väntar.");
            }
            Order next = _orders.Peek();
            next.PrintOrder();
        }
        //Skriver ut antalet beställningar i kön.
        public void ShowOrderCount()
        {
            Console.WriteLine($"Antal beställningar i kön {_orders.Count}.");
        }
    }
}
