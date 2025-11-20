using Order.Entities;
using System;
using System.Globalization;
using System.Collections.Generic;
namespace Order
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the number of products: ");
            int n = int.Parse(Console.ReadLine());
            List<Product> products = new List<Product>();

            for(int i = 1; i <= n; i ++)
            {

                Console.WriteLine($"Product #{i} data:");
                Console.Write("Common, used or imported (c, u, i): ");
                char type = char.Parse(Console.ReadLine());
                switch (type)
                    {
                    case 'c':
                        Console.Write("Name: ");
                        string name = Console.ReadLine();

                        Console.Write("Price: ");
                        int price = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                        products.Add(new Product(name, price));
                    break;
                    case 'u':
                        Console.Write("Name: ");
                        name = Console.ReadLine();
                        Console.Write("Price: ");
                        price = int.Parse(Console.ReadLine());
                        Console.Write("Manufacture Date (dd/mm/yyyy): ");
                        DateTime dateTime = DateTime.ParseExact(
                            Console.ReadLine(),
                            "dd/MM/yyyy",
                            CultureInfo.InvariantCulture
                        );

                        products.Add(new UsedProducts(name, price, dateTime));
                    break;
                    case 'i':
                        Console.Write("Name: ");
                        name = Console.ReadLine();
                        Console.Write("Price: ");
                        price = int.Parse(Console.ReadLine());
                        Console.Write("Customs fee: ");
                        double customsFee = double.Parse(Console.ReadLine());

                        products.Add(new ImportedProduct(name, price, customsFee));
                    break;
                    }
            }
            
            Console.WriteLine();
            Console.WriteLine("Price Tags:");
            foreach( Product product in products )
            {
                Console.WriteLine(product.Name + " " + product.PriceTag() );
            }
        }
    }
}