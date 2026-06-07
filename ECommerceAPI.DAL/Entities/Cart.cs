namespace ECommerceAPI.DAL.Entities;

public class Cart
{
    public int Id { get; set; }

    // Foreign Keys
    public string UserId { get; set; } = string.Empty;

    // Navigation properties
    public virtual ApplicationUser User { get; set; } = null!;
    public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
}
