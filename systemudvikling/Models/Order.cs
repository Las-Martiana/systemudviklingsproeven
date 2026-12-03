namespace systemudvikling.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public bool AgeConfirmed { get; set; }
        public List<Product> Products { get; set; } = [];
    }
}
