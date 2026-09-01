using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC_02
{
    public class ProductSearch
    {
        public static List <Product> SearchProducts( List <Product>products ,Func<Product, bool>fliter) 
        {
            List<Product> result = new List<Product>();

            foreach(Product product in products)
            {
                if (fliter(product))
                {
                    result.Add(product);
                }
            }
            return result;

        }
        //scenario 1,2 Print the product details
        //use Action<Product> delegate to print the product details بتعمل حاجه واحده بس زي الطباعه 
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }
        //scenario 3,4 Transform the product details
        //use Func<Product,string> delegate to transform the product details بيرجعو string
        public static List<string> TransformProducts(List<Product> products,Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }

        //scenario 5 Filter the product details
        //use Predicate<Product> delegate to filter the product details بيرجعو bool 
        public static List<Product> FilterProducts(List<Product> products,Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }

    }
}
