namespace Ap.Application.DTOs
{
    public class ProductDto
    {

        public long Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        public int StockQuantity { get; set; } = 0;

        public long CategoryId { get; set; }

        public string CategoryName { get; set; } = string.Empty;
    }
}
