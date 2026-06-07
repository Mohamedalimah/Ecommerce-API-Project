namespace ECommerceAPI.DAL.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int Quantity { get; set; }

    // Foreign Keys
    public int CartId { get; set; }
    public int ProductId { get; set; }

    // Navigation properties
    public virtual Cart Cart { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
