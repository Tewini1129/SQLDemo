using System;
using System.Collections.Generic;
using System.Text;

namespace SQLDemo.Migrations
{
    public class ProductService
    {
        private readonly AppDbContext db;
        public ProductService()
        {
            db = new AppDbContext();
        }

        //Add Product to database
        public void AddProduct(Product product)
        {
            db.Products.Add(product);
            db.SaveChanges();
            Console.WriteLine("Added product successfully");

        }

        //Read All Products
        public List<Product> GetProducts()
        {
            return db.Products.ToList();
        }

        public Product GetProduct(int id)
        {
            return db.Products.Find(id);
        }
    }
}
