using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CustomersController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CustomersController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /Customers
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_CustomerTable", vm);
            }
            return View(vm);
        }

        private CustomerPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Customers> query = _db.Customers.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(c => EF.Functions.Like(c.FirstName, $"%{keyword}%")
                                      || (c.LastName != null && EF.Functions.Like(c.LastName, $"%{keyword}%"))
                                      || (c.Email != null && EF.Functions.Like(c.Email, $"%{keyword}%"))
                                      || (c.Phone != null && EF.Functions.Like(c.Phone, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Customers> ordered = query.OrderByDescending(c => c.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new CustomerPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/Customers/Index"
            };
        }

        // POST: /Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Customers model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.FirstName))
            {
                ModelState.AddModelError(nameof(model.FirstName), "名字為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.CustomerId = 0;
            model.ExternalId = model.ExternalId == Guid.Empty ? null : model.ExternalId;
            model.FirstName = model.FirstName.Trim();
            if (!string.IsNullOrWhiteSpace(model.LastName)) model.LastName = model.LastName.Trim();
            model.CreatedAt = DateTime.UtcNow;
            _db.Customers.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CustomerTable", vm);
        }

        // POST: /Customers/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Customers model)
        {
            if (model == null || model.CustomerId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Customers.FirstOrDefault(c => c.CustomerId == model.CustomerId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.FirstName))
            {
                ModelState.AddModelError(nameof(model.FirstName), "名字為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.FirstName = model.FirstName.Trim();
            entity.LastName = string.IsNullOrWhiteSpace(model.LastName) ? null : model.LastName.Trim();
            entity.Email = model.Email;
            entity.Phone = model.Phone;
            entity.Address = model.Address;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CustomerTable", vm);
        }

        // POST: /Customers/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int CustomerId)
        {
            if (CustomerId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Customers.FirstOrDefault(c => c.CustomerId == CustomerId);
            if (entity != null)
            {
                try
                {
                    _db.Customers.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CustomerTable", vm);
        }
    }
}
