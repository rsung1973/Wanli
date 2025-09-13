using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class ReviewsController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public ReviewsController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /Reviews
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_ReviewTable", vm);
            }
            return View(vm);
        }

        private ReviewPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Reviews> query = _db.Reviews.AsNoTracking()
                .Include(r => r.Reservation).ThenInclude(res => res.Customer)
                .Include(r => r.Site).ThenInclude(s => s.Campground);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(r => (r.Title != null && EF.Functions.Like(r.Title, $"%{keyword}%"))
                                      || (r.Body != null && EF.Functions.Like(r.Body, $"%{keyword}%"))
                                      || (r.Reservation != null && EF.Functions.Like(r.Reservation.ReservationNumber, $"%{keyword}%"))
                                      || (r.Site != null && EF.Functions.Like(r.Site.SiteNumber, $"%{keyword}%"))
                                      || (r.Site != null && r.Site.Campground.Name != null && EF.Functions.Like(r.Site.Campground.Name, $"%{keyword}%"))
                                      );
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Reviews> ordered = query.OrderByDescending(r => r.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new ReviewPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/Reviews/Index",
                Reservations = _db.Reservations.AsNoTracking().OrderByDescending(r => r.CreatedAt).Take(200).ToList(),
                Sites = _db.Sites.AsNoTracking().OrderBy(s => s.SiteNumber).ToList()
            };
        }

        // POST: /Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Reviews model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (model.Rating <= 0 || model.Rating > 5)
            {
                ModelState.AddModelError(nameof(model.Rating), "評分需介於 1 到 5");
            }
            if (model.ReservationId == null && model.SiteId == null)
            {
                ModelState.AddModelError(string.Empty, "請至少指定預約或營位");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.ReviewId = 0;
            model.CreatedAt = DateTime.UtcNow;
            _db.Reviews.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReviewTable", vm);
        }

        // POST: /Reviews/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Reviews model)
        {
            if (model == null || model.ReviewId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Reviews.FirstOrDefault(r => r.ReviewId == model.ReviewId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.Rating <= 0 || model.Rating > 5)
            {
                ModelState.AddModelError(nameof(model.Rating), "評分需介於 1 到 5");
            }
            if (model.ReservationId == null && model.SiteId == null)
            {
                ModelState.AddModelError(string.Empty, "請至少指定預約或營位");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.Rating = model.Rating;
            entity.Title = model.Title;
            entity.Body = model.Body;
            entity.ReservationId = model.ReservationId;
            entity.SiteId = model.SiteId;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReviewTable", vm);
        }

        // POST: /Reviews/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long ReviewId)
        {
            if (ReviewId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Reviews.FirstOrDefault(r => r.ReviewId == ReviewId);
            if (entity != null)
            {
                try
                {
                    _db.Reviews.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_ReviewTable", vm);
        }
    }
}
