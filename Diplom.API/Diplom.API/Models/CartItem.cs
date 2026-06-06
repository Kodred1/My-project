namespace Diplom.API.Models;

public class CartItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public int Count { get; set; }
}