namespace lesson16.Models
{
    public class Order
    {
        public Guid Id { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string Status { get; set; } = "New";

        public List<OrderItem> Items { get; set; } = new();
    }
}