using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ecommerce_Project.Model;
using System.Security.Principal;
using System.Text;
using System.Security.Cryptography;

namespace Ecommerce_Project.Controllers
{
	public class AccountsController : Controller
	{
		private readonly E_comercialContext _context;

		public AccountsController(E_comercialContext context)
		{
			_context = context;
		}

		// GET: Accounts
		public async Task<IActionResult> Index()
		{
			return View(await _context.Accounts.ToListAsync());
		}

		// GET: Accounts/Details/5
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

		//GET:auto create IdAcc
		public string GenerateNextAccountId()
		{
			// Retrieve the maximum existing Id_pro
			string maxIdAcc = _context.Accounts
				.Select(p => p.IdAcc)
				.OrderByDescending(id => id)
				.FirstOrDefault();

			// Generate the next Id_pro
			int nextNumber = 1;
			if (!string.IsNullOrEmpty(maxIdAcc))
			{
				string numericPart = maxIdAcc.Substring(2); // Extract numeric part
				if (int.TryParse(numericPart, out int numericValue))
				{
					nextNumber = numericValue + 1;
				}
			}

			string nextIdAcc = $"AC{nextNumber:D3}"; // Format the new Id_acc

			return nextIdAcc;
		}

		// GET: Accounts/Create
		public IActionResult Register()
		{

			//ViewData["IdAcc"] = new SelectList(_context.Accounts, "IdAcc", "IdAcc");
			//ViewData["Status"] = new SelectList(_context.Accounts, "Status", "Status");
			//ViewData["IsAdmin"] = new SelectList(_context.Accounts, "IsAdmin", "IsAdmin");
			//ViewData["DateCreate"] = new SelectList(_context.Accounts, "DateCreate", "DateCreate");
			//ViewData["LastLogin"] = new SelectList(_context.Accounts, "LastLogin", "LastLogin");


			return View("Register");
		}

		// POST: Accounts/Create
		// To protect from overposting attacks, enable the specific properties you want to bind to.
		// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Register([Bind("Username,Password,Fullname,Email,Phone,Gender,Birthday,IsSeller")] Account account)
		{
			if (ModelState.IsValid)
			{
				account.IdAcc = GenerateNextAccountId();
				account.Status = 1;
				account.IsAdmin = 0;
				account.DateCreate = DateTime.Now;
				account.LastLogin = DateTime.Now;
				account.Password = GetMD5(account.Password);

				_context.Add(account);
				await _context.SaveChangesAsync();
				return RedirectToAction("Index", "Home");
				//return RedirectToAction("ActionOrViewName", "ControllerName");

			}
			return View(account);
		}

		// GET: Accounts/Edit/5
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

		// POST: Accounts/Edit/5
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

		// GET: Accounts/Delete/5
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

		// POST: Accounts/Delete/5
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

		//create a string MD5
		public static string GetMD5(string str)
		{
			MD5 md5 = new MD5CryptoServiceProvider();
			byte[] fromData = Encoding.UTF8.GetBytes(str);
			byte[] targetData = md5.ComputeHash(fromData);
			string byte2String = null;

			for (int i = 0; i < targetData.Length; i++)
			{
				byte2String += targetData[i].ToString("x2");

			}
			return byte2String;
		}
	}
}
