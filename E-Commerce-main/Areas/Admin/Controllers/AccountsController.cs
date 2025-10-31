using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ecommerce_Project.Model;

namespace Ecommerce_Project.Areas.Admin.Controllers
{
	[Area("Admin")]
	public class AccountsController : Controller
	{
		private readonly E_comercialContext _context;

		public AccountsController(E_comercialContext context)
		{
			_context = context;
		}

		// GET: Admin/Accounts
		public IActionResult Index()
		{
			return View();
		}
        public IActionResult MonthlyAccountStats()
        {
            var monthlyStats = _context.Accounts
                .GroupBy(a => new { Month = a.DateCreate.Month, Status = a.Status })
                .Select(g => new { g.Key.Month, g.Key.Status, Count = g.Count() })
                .OrderBy(g => g.Month)
                .ThenBy(g => g.Status)
                .ToList();

            var statsByMonth = monthlyStats
                .GroupBy(m => m.Month)
                .ToDictionary(
                    group => group.Key,
                    group => group.ToDictionary(item => item.Status, item => item.Count)
                );

            ViewData["StatsByMonth"] = statsByMonth;

            return View("Index");
        }


        // GET: Admin/Accounts/Details/5
        public async Task<IActionResult> Details(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var account = await _context.Accounts
				.FirstOrDefaultAsync(m => m.IdAcc == id);
			if (account == null)
			{
				return NotFound();
			}

			return View(account);
		}

		// GET: Admin/Accounts/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: Admin/Accounts/Create
		// To protect from overposting attacks, enable the specific properties you want to bind to.
		// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create([Bind("IdAcc,Username,Password,Status,Fullname,Email,Phone,Gender,Birthday,IsAdmin,IsSeller,DateCreate,LastLogin")] Account account)
		{
			if (ModelState.IsValid)
			{
				_context.Add(account);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}
			return View(account);
		}

		// GET: Admin/Accounts/Edit/5
		public async Task<IActionResult> Edit(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var account = await _context.Accounts.FindAsync(id);
			if (account == null)
			{
				return NotFound();
			}
			return View(account);
		}

		// POST: Admin/Accounts/Edit/5
		// To protect from overposting attacks, enable the specific properties you want to bind to.
		// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, [Bind("IdAcc,Username,Password,Status,Fullname,Email,Phone,Gender,Birthday,IsAdmin,IsSeller,DateCreate,LastLogin")] Account account)
		{
			if (id != account.IdAcc)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(account);
					await _context.SaveChangesAsync();
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!AccountExists(account.IdAcc))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(Index));
			}
			return View(account);
		}

		// GET: Admin/Accounts/Delete/5
		public async Task<IActionResult> Delete(string id)
		{
			if (id == null)
			{
				return NotFound();
			}

			var account = await _context.Accounts
				.FirstOrDefaultAsync(m => m.IdAcc == id);
			if (account == null)
			{
				return NotFound();
			}

			return View(account);
		}

		// POST: Admin/Accounts/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(string id)
		{
			var account = await _context.Accounts.FindAsync(id);
			_context.Accounts.Remove(account);
			await _context.SaveChangesAsync();
			return RedirectToAction(nameof(Index));
		}

		private bool AccountExists(string id)
		{
			return _context.Accounts.Any(e => e.IdAcc == id);
		}
	}
}
