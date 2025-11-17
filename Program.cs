namespace Labb4_Generic_collections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunResturant();
        }
        public static void RunResturant()
        {
            Resturant resturant = new Resturant();

            resturant.AddToMenu(new MenuItem(1, "Pizza", 100));
            resturant.AddToMenu(new MenuItem(2, "Pasta", 89));
            resturant.AddToMenu(new MenuItem(3, "Hamburgare", 120));
            resturant.AddToMenu(new MenuItem(4, "Tacos", 50));
            resturant.AddToMenu(new MenuItem(5, "Sallad", 55));
            resturant.AddToMenu(new MenuItem(6, "Pannacotta", 45));
            Console.ReadKey();
            Console.Clear();

            resturant.ShowMenu();

            List<MenuItem> order1Items = new List<MenuItem>()
            {
                new MenuItem(1,"Pizza",100),
                new MenuItem(2,"Tacos",50)
            };
            List<MenuItem> order2Items = new List<MenuItem>()
            {
                new MenuItem(1,"Pizza",100),
                new MenuItem(2,"Tacos",50),
                new MenuItem(3,"Pannacotta",45)
            };
            List<MenuItem> order3Items = new List<MenuItem>()
            {
                new MenuItem(1,"Pizza",100),
                new MenuItem(2,"Tacos",50),
                new MenuItem(3,"Sallad",55),
                new MenuItem(4,"Hamburgare",120)
            };
            resturant.CreateOrder(new Order(order1Items,1));
            resturant.CreateOrder(new Order(order2Items,2));
            resturant.CreateOrder(new Order(order3Items,3));
            Console.ReadKey();
            resturant.ShowOrders();
            Console.ReadKey();
            resturant.ShowOrderCount();
            Console.ReadKey();
            resturant.ShowNextOrder();
            Console.ReadKey();
            resturant.HandleOrder();
            Console.ReadKey();
            resturant.ShowOrderCount();
            Console.ReadKey();
            List<MenuItem> order4Items = new List<MenuItem>()
            {
                new MenuItem(1,"Pizza",100),
                new MenuItem(2,"Pizza",100)
            };
            resturant.CreateOrder(new Order(order4Items, 4));
            Console.ReadKey();
            resturant.ShowOrderCount();
            Console.ReadKey();
            resturant.HandleOrder();
            Console.ReadKey();
            resturant.HandleOrder();
            Console.ReadKey();
            resturant.ShowOrderCount();
            Console.ReadKey();
            resturant.ShowNextOrder();
            Console.ReadKey();
            resturant.HandleOrder();
            Console.ReadKey();
            resturant.ShowOrderCount();
            Console.ReadKey();

            string text = "HORSE HORSE HORSE HÄST HÄST HÄST HORSE HORSE HORSE";
            ConsoleColor[] colors = { ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Green, ConsoleColor.Cyan, ConsoleColor.Magenta };
            Random rnd = new Random();
            for (int i = 0; i < 20; i++)
            {
                Console.SetCursorPosition(0, Console.CursorTop);
                Console.ForegroundColor = colors[rnd.Next(colors.Length)];
                Console.Write(text);
                Thread.Sleep(200);
            }
            Console.ResetColor();
            Console.WriteLine(); 
        }
    }
}
