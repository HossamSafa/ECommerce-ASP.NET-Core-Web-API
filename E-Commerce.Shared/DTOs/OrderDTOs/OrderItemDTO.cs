namespace E_Commerce.Shared.DTOs.OrderDTOs
{
    public class OrderItemDTO
    {
        public string ProductName { get; init; } = string.Empty;
        public string PictureUrl { get; init; } = string.Empty;
        public decimal Price { get; init; }
        public int Quantity { get; init; }
    }



    // string ProductName, string PictureUrl, decimal Price, int Quantity

}