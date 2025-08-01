using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the price of the item: ");
            float price = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter the quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            if (price > 0 && quantity > 0)
            {
                float total = price * quantity;
                Console.WriteLine($"Total cost: Php{total.ToString("0.00")}");
            }
            else
            {
                Console.WriteLine("Price and quantity must be positive");
            }

        }
    }

}