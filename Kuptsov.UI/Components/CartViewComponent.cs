using Kuptsov.Domain.Entities;
using Kuptsov.UI.Services;
using Microsoft.AspNetCore.Mvc;


namespace Kuptsov.UI.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart");
            return View(cart);
        }

    }
}
