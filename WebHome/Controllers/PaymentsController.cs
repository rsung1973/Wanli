using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class PaymentsController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public PaymentsController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /Payments
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_PaymentTable", vm);
            }
            return View(vm);
        }

        private PaymentPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Payments> query = _db.Payments.AsNoTracking().Include(p => p.Reservation).ThenInclude(r => r.Customer);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(p => EF.Functions.Like(p.Reservation.ReservationNumber, $"%{keyword}%")
                                      || (p.PaymentMethod != null && EF.Functions.Like(p.PaymentMethod, $"%{keyword}%"))
                                      || (p.ProviderReference != null && EF.Functions.Like(p.ProviderReference, $"%{keyword}%"))
                                      || (p.Reservation.Customer.FirstName + " " + (p.Reservation.Customer.LastName ?? ""))
                                            .Contains(keyword));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Payments> ordered = query.OrderByDescending(p => p.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new PaymentPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/Payments/Index",
                Reservations = _db.Reservations.AsNoTracking().OrderByDescending(r => r.CreatedAt).Take(200).ToList(),
                StatusOptions = new[] { "Pending", "Paid", "Failed", "Refunded" },
                Methods = new[] { "Cash", "CreditCard", "BankTransfer", "Online" }
            };
        }

        // POST: /Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Payments model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (model.ReservationId <= 0)
            {
                ModelState.AddModelError(nameof(model.ReservationId), "請選擇預約");
            }
            if (model.Amount <= 0)
            {
                ModelState.AddModelError(nameof(model.Amount), "金額需大於 0");
            }
            if (string.IsNullOrWhiteSpace(model.Currency))
            {
                ModelState.AddModelError(nameof(model.Currency), "貨幣為必填");
            }
            if (string.IsNullOrWhiteSpace(model.Status))
            {
                model.Status = "Pending";
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.PaymentId = 0;
            model.CreatedAt = DateTime.UtcNow;
            _db.Payments.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_PaymentTable", vm);
        }

        // POST: /Payments/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Payments model)
        {
            if (model == null || model.PaymentId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Payments.FirstOrDefault(p => p.PaymentId == model.PaymentId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.ReservationId <= 0)
            {
                ModelState.AddModelError(nameof(model.ReservationId), "請選擇預約");
            }
            if (model.Amount <= 0)
            {
                ModelState.AddModelError(nameof(model.Amount), "金額需大於 0");
            }
            if (string.IsNullOrWhiteSpace(model.Currency))
            {
                ModelState.AddModelError(nameof(model.Currency), "貨幣為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.ReservationId = model.ReservationId;
            entity.Amount = model.Amount;
            entity.Currency = model.Currency;
            entity.PaymentMethod = model.PaymentMethod;
            entity.ProviderReference = model.ProviderReference;
            entity.PaidAt = model.PaidAt;
            entity.Status = string.IsNullOrWhiteSpace(model.Status) ? entity.Status : model.Status;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_PaymentTable", vm);
        }

        // POST: /Payments/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long PaymentId)
        {
            if (PaymentId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Payments.FirstOrDefault(p => p.PaymentId == PaymentId);
            if (entity != null)
            {
                try
                {
                    _db.Payments.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_PaymentTable", vm);
        }
    }
}
