using AdvC02.Classes;

namespace AdvC02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            List<Product> products = Product.Products;
            List<Product> electronics = Product.SearchProducts(products, p => p.Category == "Electronics");
            Console.WriteLine("--------Electronics Products--------");
            foreach (var product in electronics)
                Console.WriteLine(product);
                Console.WriteLine();
            List<Product> CheapProducts = Product.SearchProducts(products, p => p.Price < 50);
            Console.WriteLine("--------Cheap Products--------");
            foreach (var product in CheapProducts)
                Console.WriteLine(product);
                Console.WriteLine();
            List<Product> InStockProducts = Product.SearchProducts(products, p => p.Stock > 0);
            Console.WriteLine("--------In Stock Products--------");
            foreach (var product in InStockProducts)
                Console.WriteLine(product);
            Console.WriteLine();
            List<Product> ClothingProducts = Product.SearchProducts(products,p =>p.Price < 100);
            Console.WriteLine("--------Clothing Products--------");
            foreach (var product in ClothingProducts)
                Console.WriteLine(product);
                Console.WriteLine();

            #endregion
        }
    }
}
