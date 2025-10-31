using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ecommerce_Project.Extension;
using Ecommerce_Project.ModelViews;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Project.Controllers.Components
{
    public class NumberCartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {   
            var cart = HttpContext.Session.Get<List<CartCartItem>>("Cart");
            return View(cart);
        }
    }
}