using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.OrderModule
{
    public class Order : BaseEntity<Guid>
    {
        public string UserEmail { get; set; } = default!;
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public OrderAddress Address { get; set; } = default!;
        public DeliveryMethod DeliveryMethod { get; set; } = default!; 
        public int DeliveryMethodId { get; set; } // Fk
        public ICollection<OrderItem> Items { get; set; } = [];
        public decimal SubTotal { get; set; } // Total Price Of Items
        //public decimal Total { get; set; } // SubTotal + DeliveryMethodCost
        public decimal GetTotal() => SubTotal + DeliveryMethod.Price;
    }
}
