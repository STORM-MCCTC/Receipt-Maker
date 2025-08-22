using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Receipt_Maker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Item Name: ");
            string StrItemName = Console.ReadLine();
            Console.WriteLine("Item Price: ");
            string StrItemPrice = Console.ReadLine();
            Console.WriteLine("Item Qty: ");
            string StrItemQty = Console.ReadLine();

            double IntItemPrice = double.Parse(StrItemPrice);
            int IntItemQty = int.Parse(StrItemQty);
            double SubTotal = IntItemPrice * IntItemQty;

            double taxRate = 0.0725;
            double Tax = SubTotal * taxRate;

            double Total = Tax * SubTotal;

            Console.WriteLine("==== Receipt ====");
            Console.WriteLine($"Item Name: {StrItemName}");
            Console.WriteLine($"Item Price: ${IntItemPrice:F2}");
            Console.WriteLine($"Quantity: {IntItemQty}");
            Console.WriteLine($"Subtotal: ${SubTotal:F2}");
            Console.WriteLine($"Tax (7.25%): ${Tax:F2}");
            Console.WriteLine($"Total: ${Total:F2}");
        }
    }
}
