using SQLDemo.Migrations;
namespace SQLDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var dbService = new ProductService();

            //Product cola = new Product();
            //cola.Name = "Coca cola";
            //cola.Price = 9.99m;
            //cola.CreatedData = DateTime.Now;

            //dbService.AddProduct(cola);

            var products = dbService.GetProducts();

            Console.WriteLine("All Products in data base");
            foreach(var p in products)
            {
                Console.WriteLine($"{p.Name} {p.Price} {p.CreatedData}");
            }

            dbService.GetProducts();
            Console.WriteLine("\nReading one product");
            var product = dbService.GetProduct(2);
            Console.WriteLine($"-{product.Name}");
        }
    }
}
