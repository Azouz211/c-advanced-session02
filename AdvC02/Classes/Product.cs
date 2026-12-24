using System;
using System.Collections.Generic;
using System.Text;

namespace AdvC02.Classes
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }


        public static List<Product> Products = new()
        {
            new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
            new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
            new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
            new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
            new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
            new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
            new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
            new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
            new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
            new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
        };


        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {

            if (products is null)
                throw new ArgumentNullException();
            if (filter is null)
                throw new ArgumentNullException();

            List<Product> results = new();
            foreach (var product in products)
            {
                if (filter(product))
                    results.Add(product);
            }
            return results;
        }

        public static void Report (List<Product> products , Action<Product> format )
        {
            if (products is null)
                throw new ArgumentNullException();
            if (format is null)
                throw new ArgumentNullException();
            foreach (var product in products)
            {
                format(product);
            }
        }

        public static List<TResult> TransformProducts<TResult>(List<Product> products,Func<Product, TResult> transform)
        {
            ArgumentNullException.ThrowIfNull(products);
            ArgumentNullException.ThrowIfNull(transform);

            var results = new List<TResult>();
            foreach (var product in products)
            {
                results.Add(transform(product));
            }

            return results;
        }

        public static List<Product> FilterProducts (List<Product> products, Predicate<Product> filter)
        {
            if (products is null)
                throw new ArgumentNullException();
            if (filter is null)
                throw new ArgumentNullException();
            List<Product> results = new();
            foreach (var product in products)
            {
                if (filter(product))
                    results.Add(product);
            }
            return results;
        }

        public static List<string> LowStock (List <Product> products , Func<Product, string> alert )
        {
            if (products is null)
                throw new ArgumentNullException();
            if (alert is null)
                throw new ArgumentNullException();
            List<string> results = new();
            foreach (var product in products)
            {
                if (product.Stock < 20)
                    results.Add(alert(product));
            }
            return results;
        }
        




    }
}
