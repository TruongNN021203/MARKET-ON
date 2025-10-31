using Microsoft.AspNetCore.Mvc;
using Ecommerce_Project.Model;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Project.Areas.Seller.Controllers
{
    [Area("Seller")]
    [ValidateSeller]
    public class OrdersController : Controller
    {
        private readonly E_comercialContext _context;

		public OrdersController(E_comercialContext context)
		{
			_context = context;
		}
        public async Task<IActionResult> Index()
        {
            var data = await _context.Orders.ToListAsync();
            return View(data);
        }
        public IActionResult Cancel()
        {
            return View();
        }
    }
}
