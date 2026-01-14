// Описує модель клієнта для програми, де зберігаються його дані та список його замовлень (Orders)
using System.Collections.Generic;

namespace FootballStoreApp.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}