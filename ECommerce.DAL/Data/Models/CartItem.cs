namespace ECommerce.DAL.Data.Models
{
    public class CartItem:Base
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public int Quantity { get; set; }
        public decimal SubTotal { get; set; }
    }
}