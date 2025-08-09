using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> cart = new List<string>();
            bool running = true;

            Console.WriteLine("Shopping Cart System");
            while (running)
            {
                Console.WriteLine("\nOptions:");
                Console.WriteLine("1. Add item");
                Console.WriteLine("2. Remove item");
                Console.WriteLine("3. View cart");
                Console.WriteLine("4. Clear cart");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice (1-5): ");

                string input = Console.ReadLine();
                Console.WriteLine();

                switch (input)
                {
                    case "1":
                        Console.Write("Enter item to add: ");
                        string newItem = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newItem))
                        {
                            cart.Add(newItem);
                            Console.WriteLine($"'{newItem}' added to cart.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid item name.");
                        }
                        break;

                    case "2": 
                        if (cart.Count == 0)
                        {
                            Console.WriteLine("Cart is already empty.");
                            break;
                        }

                        Console.Write("Enter item to remove: ");
                        string itemToRemove = Console.ReadLine();
                        if (cart.Remove(itemToRemove))
                        {
                            Console.WriteLine($"'{itemToRemove}' removed from cart.");
                        }
                        else
                        {
                            Console.WriteLine("Item not found in cart.");
                        }
                        break;

                    case "3": 
                        if (cart.Count == 0)
                        {
                            Console.WriteLine("Your cart is empty.");
                        }
                        else
                        {
                            Console.WriteLine("Your cart contains:");
                            for (int i = 0; i < cart.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {cart[i]}");
                            }
                        }
                        break;

                    case "4": 
                        cart.Clear();
                        Console.WriteLine("Cart cleared.");
                        break;

                    case "5": 
                        running = false;
                        Console.WriteLine("Thank you for shopping!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter 1-5.");
                        break;
                }
            }
        }
    }
}