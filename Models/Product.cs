namespace ProductApiAdo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public int OwnerId { get; set; }
        public required string ProductName { get; set; }
        public decimal Price { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public required string? OwnerFirstName { get; set; }
        public required string? OwnerLastName { get; set; }
    }
}