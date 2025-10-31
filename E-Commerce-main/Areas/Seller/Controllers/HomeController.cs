using Ecommerce_Project.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Project.Areas.Seller.Controllers
{
	[Area("Seller")]
    [ValidateSeller]
    public class HomeController : Controller
	{
		private readonly E_comercialContext _context;
		public HomeController(E_comercialContext context)
		{
			_context = context;
		}
		public IActionResult Index()
		{
				return View();
			}
		}
	}
