using CommunityToolkit.Mvvm.Messaging.Messages;

namespace DIPLOM.Models;

// Сообщение для обновления лайков (сердечек)
public class FavoriteChangedMessage : ValueChangedMessage<int>
{
    public bool IsFavorite { get; }
    public FavoriteChangedMessage(int productId, bool isFavorite) : base(productId) => IsFavorite = isFavorite;
}

// Сообщение для обновления счетчика корзины
public class CartChangedMessage : ValueChangedMessage<int>
{
    public bool IsInCart { get; }
    public int Count { get; }
    public CartChangedMessage(int productId, bool isInCart, int count) : base(productId)
    {
        IsInCart = isInCart;
        Count = count;
    }
}