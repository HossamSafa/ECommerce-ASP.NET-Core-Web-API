using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DTOs.OrderDTOs
{
    public class OrderToReturnDTO
    {
       public Guid Id { get; init; }
       public string UserEmail { get; init; } = string.Empty;
       public ICollection<OrderItemDTO> Items { get; init; } = new List<OrderItemDTO>();
        public AddressDTO Address { get; init; } = null!;

        public string DeliveryMethod {  get; init; } = string.Empty;

        public string OrderStatus {  get; init; } = string.Empty;

        public DateTimeOffset OrderDate { get; init; } 
        
        public decimal SubTotal { get; init; }
        public decimal Total { get; init; }

    }

}
