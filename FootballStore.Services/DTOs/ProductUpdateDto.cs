// Визначає DTO для оновлення продукту, тобто об’єкт, який використовується у PUT-запитах для редагування даних існуючого продукту
namespace FootballStore.Services.DTOs
{
    // DTO для оновлення продукту (PUT)
    public class ProductUpdateDto
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
