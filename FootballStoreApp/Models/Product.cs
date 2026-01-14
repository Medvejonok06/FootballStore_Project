// Описує модель продукту з основними властивостями, які зберігають інформацію про товари в магазині
namespace FootballStoreApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}