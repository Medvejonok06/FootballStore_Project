// Описує модель товару в замовленні, де зберігаються Id, зв’язки з Order і Product через OrderId та ProductId, а також Quantity і PricePerUnit
namespace FootballStoreApp.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        
        public int OrderId { get; set; }
        public Order Order { get; set; }
        
        public int ProductId { get; set; }
        public Product Product { get; set; }
        
        public int Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
    }
}