// Визначає DTO для відображення продукту, тобто об’єкт, який повертається у GET-відповідях API для читання даних про продукт
namespace FootballStore.Services.DTOs
{
    // DTO для читання (Використовується у GET відповідях)
    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}