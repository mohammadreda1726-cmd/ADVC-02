using System.Xml.Linq;

namespace ADVC_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product{Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10},
                new Product{Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25},
                new Product{Id = 3, Name = "T-shirt", Category = "Clothing", Price = 30, Stock = 100},
                new Product{Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50},
                new Product{Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200},
                new Product{Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80},
                new Product{Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30},
                new Product{Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60},
                new Product{Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40},
                new Product{Id = 10,Name ="Jacket", Category = "Clothing", Price = 120, Stock = 15}
            };
            #region tisk1
            // search for all prodect un the "Electronics " category using the ProductSearch class and a lambda expression
            List<Product> electronics = ProductSearch.SearchProducts(catalog, P => P.Category == "Electronics");
            Console.WriteLine(".... Electronics products:");
            foreach (Product product in electronics)
            {
                Console.WriteLine($"{product.Name} - ${product.Price}");
            }

            // search for all products with a price ceper than 50 using the ProductSearch class and a lambda expression
            List<Product> cheaperthan50= ProductSearch.SearchProducts(catalog, P => P.Price < 50);
            Console.WriteLine("\n....Products cheaper than $50:");
            foreach (Product product in cheaperthan50)
            {
                Console.WriteLine($"{product.Name} - ${product.Price}");
            }


            // search for all products that are in stock using the ProductSearch class and a lambda expression
            List<Product> instock = ProductSearch.SearchProducts(catalog, p => p.Stock > 0);
            Console.WriteLine("\n....Products that are in stock:");
            foreach (Product product in instock)
            {
                Console.WriteLine($"{product.Name} - Stock: {product.Stock}");
            }


            // search for all products in the "Clothing" category that are priced under 100 using the ProductSearch class and a lambda expression
            List<Product> clothingUnder100 = ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            Console.WriteLine("\n....Clothing products under $100:");
            foreach (Product product in clothingUnder100)
            {
                Console.WriteLine($"{product.Name} - ${product.Price}");
            }

            #endregion

            #region Scenario 1,2
            // Scenario 1: Print a short report of all products in the catalog
            Console.WriteLine("Short Report:");

            ProductSearch.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            // Scenario 2

            Console.WriteLine("\nDetailed Report:");

            ProductSearch.PrintReport(catalog, p =>
            {
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
            });
            #endregion

            #region Scenario 3,4
            // Scenario 3
            Console.WriteLine("Summary List:");

            List<string> summary = ProductSearch.TransformProducts(catalog,p => $"{p.Name} (${p.Price})");

            foreach (string item in summary)
            {
                Console.WriteLine(item);
            }

            // Scenario 4
            Console.WriteLine("\nPrice Label:");

            List<string> priceLabels = ProductSearch.TransformProducts(catalog,p => p.Price > 100 ? "Expensive!" : "Affordable");

            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");
            }
            #endregion

            #region Scenario 5
            // Scenario 5
            Console.WriteLine("\nLow-Stock Alert:");

            List<Product> lowStock = ProductSearch.FilterProducts(catalog,p => p.Stock < 20);

            foreach (Product product in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }
            #endregion

           
        }
    }
}
