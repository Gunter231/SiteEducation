using Microsoft.AspNetCore.Mvc;
using SiteEducation.Repositories;

namespace SiteEducation.Views.Shared.Components.Cart
{
    public class CartViewComponent(ICartsRepository cartsRepository) : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = cartsRepository.TryGetByUserId(Constants.UserId);
            var productsCount = cart?.Quantity ?? 0;

            return View("Cart", productsCount);
        }
    }
}
