namespace JWT_Authentication_Authorization_API.Models
{
    public class Product
    {
        public static IList<Product> Products = new List<Product>()
        {
            new Product() { ProductId = 1, ProductName = "Product 1" },
            new Product() { ProductId = 2, ProductName = "Product 2" },
            new Product() { ProductId = 3, ProductName = "Product 3" },
            new Product() { ProductId = 4, ProductName = "Product 4" },
            new Product() { ProductId = 5, ProductName = "Product 5" }
        };
        public int ProductId { get; set; }
        public string ProductName { get; set; }
    }
}
