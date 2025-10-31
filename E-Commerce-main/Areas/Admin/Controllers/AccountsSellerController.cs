using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Ecommerce_Project.Model;
using Ecommerce_Project.Areas.Admin.ViewModels;

namespace Ecommerce_Project.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountsSellerController : Controller
    {
        private readonly E_comercialContext _context;

        public AccountsSellerController(E_comercialContext context)
        {
            _context = context;
        }

        // GET: Admin/Accounts
        public async Task<IActionResult> Index()
        {
            return View(await _context.Accounts.ToListAsync());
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
        public async Task<IActionResult> Create([Bind("IdAcc,Username,Password,Status,Fullname,Email,Phone,IdAddress,Gender,Birthday,IsAdmin,IsSeller,DateCreate,LastLogin")] Account account)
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

            var viewModel = new EditAccountViewModel
            {
                IdAcc = account.IdAcc,
                Username = account.Username,
                Password = account.Password,
                Fullname = account.Fullname,
                Email = account.Email,
                Phone = account.Phone,
                Gender = account.Gender,
                Birthday = account.Birthday,
                IsSeller = account.IsSeller
            };

            return View(viewModel);
        }

        // POST: Admin/Accounts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditAccountViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingAccount = await _context.Accounts.FindAsync(viewModel.IdAcc);

                    if (existingAccount == null)
                    {
                        return NotFound();
                    }

                    existingAccount.Username = viewModel.Username;
                    existingAccount.Password = viewModel.Password;
                    existingAccount.Fullname = viewModel.Fullname;
                    existingAccount.Email = viewModel.Email;
                    existingAccount.Phone = viewModel.Phone;
                    existingAccount.Gender = viewModel.Gender;
                    existingAccount.Birthday = viewModel.Birthday;
                    existingAccount.IsSeller = viewModel.IsSeller;

                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(viewModel.IdAcc))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            return View(viewModel);
        }

        // GET: Admin/Accounts/Delete/5
        public async Task<IActionResult> Disable(string id)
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
        [HttpPost, ActionName("Disable")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Disablefirmed(string id)
        {
            DateTime currentTime = DateTime.Now;
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            account.Status = 0;
            account.DeactivationDate = currentTime;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        [HttpPost, ActionName("Activation")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activationfirmed(string id)
        {
            
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            account.Status = 1;
            account.DeactivationDate = null;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        private bool AccountExists(string id)
        {
            return _context.Accounts.Any(e => e.IdAcc == id);
        }

        [HttpGet]
        public IActionResult Search(string name)
        {
            var seller = from s in _context.Accounts select s;
            if (!String.IsNullOrEmpty(name))
            {
                seller = seller.Where(x => x.Fullname.Contains(name));
            }
            return View("Index", seller);
        }
    }
}
