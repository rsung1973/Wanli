using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampReservationsController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampReservationsController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /CampReservations
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ReservationTable", vm);
            }
            return View(vm);
        }

        private ReservationPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Reservations> query = _db.Reservations.AsNoTracking()
                .Include(r => r.Customer)
                .Include(r => r.Campground)
                .Include(r => r.StatusNavigation);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(r => EF.Functions.Like(r.ReservationNumber, $"%{keyword}%")
                                      || EF.Functions.Like(r.Customer.FirstName + " " + (r.Customer.LastName ?? ""), $"%{keyword}%")
                                      || (r.Campground.Name != null && EF.Functions.Like(r.Campground.Name, $"%{keyword}%"))
                                      || (r.Notes != null && EF.Functions.Like(r.Notes, $"%{keyword}%"))
                                      );
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Reservations> ordered = query.OrderByDescending(r => r.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new ReservationPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/CampReservations/Index",
                Campgrounds = _db.Campgrounds.AsNoTracking().OrderBy(c => c.Name).ToList(),
                Customers = _db.Customers.AsNoTracking().OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ToList(),
                Statuses = _db.ReservationStatuses.AsNoTracking().OrderBy(s => s.ReservationStatusId).ToList()
            };
        }

        // POST: /CampReservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Reservations model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.ReservationNumber))
            {
                model.ReservationNumber = $"R{DateTime.UtcNow:yyyyMMddHHmmssfff}"; // auto generate
            }
            if (model.CustomerId <= 0)
            {
                ModelState.AddModelError(nameof(model.CustomerId), "請選擇客戶");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (model.TotalAmount < 0)
            {
                ModelState.AddModelError(nameof(model.TotalAmount), "總金額不可為負");
            }
            if (string.IsNullOrWhiteSpace(model.Currency))
            {
                ModelState.AddModelError(nameof(model.Currency), "貨幣為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.ReservationId = 0;
            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = null;
            _db.Reservations.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReservationTable", vm);
        }

        // POST: /CampReservations/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Reservations model)
        {
            if (model == null || model.ReservationId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Reservations.FirstOrDefault(r => r.ReservationId == model.ReservationId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.CustomerId <= 0)
            {
                ModelState.AddModelError(nameof(model.CustomerId), "請選擇客戶");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (model.TotalAmount < 0)
            {
                ModelState.AddModelError(nameof(model.TotalAmount), "總金額不可為負");
            }
            if (string.IsNullOrWhiteSpace(model.Currency))
            {
                ModelState.AddModelError(nameof(model.Currency), "貨幣為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.CustomerId = model.CustomerId;
            entity.CampgroundId = model.CampgroundId;
            entity.RatePlanId = model.RatePlanId;
            entity.Status = model.Status;
            entity.TotalAmount = model.TotalAmount;
            entity.Currency = model.Currency;
            entity.Notes = model.Notes;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReservationTable", vm);
        }

        // POST: /CampReservations/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long ReservationId)
        {
            if (ReservationId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Reservations.FirstOrDefault(r => r.ReservationId == ReservationId);
            if (entity != null)
            {
                try
                {
                    _db.Reservations.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReservationTable", vm);
        }
    }
}
