namespace lesson16.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public bool IsActive { get; set; } = true;
    }
}