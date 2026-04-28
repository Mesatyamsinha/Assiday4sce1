using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assiday4sce1
{
        // Order class
        class Order
        {
            public int OrderId;
            public string ProductName;
            public double Price;
        }

        // Customer class
        class Customer
        {
            public int CustomerId;
            public string Name;
        }

        internal class Program
        {
            static void Main(string[] args)
            {
                // List -> store all orders
                List<Order> orderList = new List<Order>();

                // Dictionary -> map customer ID to customer
                Dictionary<int, Customer> customerMap = new Dictionary<int, Customer>();

                // HashSet -> unique categories
                HashSet<string> productCategories = new HashSet<string>();

                // Queue -> FIFO order processing
                Queue<Order> processingQueue = new Queue<Order>();

                // Stack -> LIFO status tracking
                Stack<string> orderStatusStack = new Stack<string>();

                // Adding Customers
                customerMap.Add(1, new Customer { CustomerId = 1, Name = "Amit" });
                customerMap.Add(2, new Customer { CustomerId = 2, Name = "Neha" });

                // Creating Orders
                Order order1 = new Order { OrderId = 101, ProductName = "Laptop", Price = 55000 };
                Order order2 = new Order { OrderId = 102, ProductName = "Mobile", Price = 22000 };

                // Adding Orders
                orderList.Add(order1);
                orderList.Add(order2);

                // Adding Categories
                productCategories.Add("Electronics");
                productCategories.Add("Mobiles");
                productCategories.Add("Electronics"); // duplicate ignored

                // Add to Queue
                processingQueue.Enqueue(order1);
                processingQueue.Enqueue(order2);

                Console.WriteLine("---- Order Processing Started ----");

                // FIFO Processing
                while (processingQueue.Count > 0)
                {
                    Order current = processingQueue.Dequeue();
                    Console.WriteLine($"Processing Order ID: {current.OrderId}");

                    orderStatusStack.Push($"Order {current.OrderId} completed");
                }

                Console.WriteLine("\n---- Order Status History ----");

                // LIFO display
                foreach (string status in orderStatusStack)
                {
                    Console.WriteLine(status);
                }

                // Update Order
                order2.Price = 21000;
                Console.WriteLine($"\nUpdated Price for Order {order2.OrderId}: {order2.Price}");

                // Remove Order
                orderList.Remove(order1);

                Console.WriteLine("\n---- Remaining Orders ----");
                foreach (Order o in orderList)
                {
                    Console.WriteLine($"OrderId: {o.OrderId}, Product: {o.ProductName}, Price: {o.Price}");
                }

                Console.WriteLine("\n---- Unique Categories ----");
                foreach (string cat in productCategories)
                {
                    Console.WriteLine(cat);
                }
            }
        }
    }

