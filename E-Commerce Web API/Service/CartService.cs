using E_Commerce_Web_API.DTOs;
using E_Commerce_Web_API.Models;
using E_Commerce_Web_API.Repositories;

namespace E_Commerce_Web_API.Service
{
    public class CartService: ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork=unitOfWork;
        }
        public async Task UpdateCartItemAsync(
    int customerId,
    int itemId,
    UpdateCartItemDto model)
        {
            var cartItem = await _unitOfWork.Carts
                .GetCartItemByIdAsync(itemId);

            if (cartItem == null)
            {
                throw new Exception("Cart item not found");
            }

            if (cartItem.Cart.CustomerId != customerId)
            {
                throw new Exception("This item does not belong to your cart");
            }

            var product = await _unitOfWork.Products
                .GetByIdAsync(cartItem.ProductId);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            if (product.StockQuantity < model.Quantity)
            {
                throw new Exception("Not enough stock");
            }

            cartItem.Quantity = model.Quantity;

            await _unitOfWork.CompleteAsync();
        }
        public async Task ClearCartAsync(int customerId)
        {
            var cart = await _unitOfWork.Carts
                .GetByCustomerIdAsync(customerId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            foreach (var item in cart.CartItems.ToList())
            {
                _unitOfWork.CartItems.Delete(item);
            }

            await _unitOfWork.CompleteAsync();
        }
        public async Task RemoveFromCartAsync(int customerId, int itemId)
        {
            var cart = await _unitOfWork.Carts
                .GetByCustomerIdAsync(customerId);

            if (cart == null)
            {
                throw new Exception("Cart not found");
            }

            var cartItem = cart.CartItems
                .FirstOrDefault(x => x.Id == itemId);

            if (cartItem == null)
            {
                throw new Exception("Item not found in your cart");
            }

            _unitOfWork.CartItems.Delete(cartItem);

            await _unitOfWork.CompleteAsync();
        }
        public async Task AddToCartAsync(
    int customerId,
    AddCartItemDto model)
        {
            var cart = await _unitOfWork.Carts
                .GetByCustomerIdAsync(customerId);

            if (cart == null)
            {
                cart = new Cart
                {
                    CustomerId = customerId,
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Carts.AddAsync(cart);
                await _unitOfWork.CompleteAsync();
            }

            var product = await _unitOfWork.Products
                .GetByIdAsync(model.ProductId);

            if (product == null)
            {
                throw new Exception("Product not found");
            }

            if (product.StockQuantity < model.Quantity)
            {
                throw new Exception("Not enough stock");
            }

            var cartItem = await _unitOfWork.Carts
                .GetCartItemAsync(cart.Id, model.ProductId);

            if (cartItem != null)
            {
                cartItem.Quantity += model.Quantity;
            }
            else
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = model.ProductId,
                    Quantity = model.Quantity
                };

                await _unitOfWork.CartItems.AddAsync(cartItem);
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
