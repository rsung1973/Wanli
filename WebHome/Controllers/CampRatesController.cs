using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampRatesController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampRatesController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /CampRates
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_RateTable", vm);
            }
            return View(vm);
        }

        private RatePageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Rates> query = _db.Rates.AsNoTracking()
                .Include(r => r.RatePlan).ThenInclude(p => p.Campground)
                .Include(r => r.SiteType);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(r => EF.Functions.Like(r.RatePlan.Name, $"%{keyword}%")
                                     || (r.SiteType != null && EF.Functions.Like(r.SiteType.Name, $"%{keyword}%"))
                                     || (r.RatePlan.Campground.Name != null && EF.Functions.Like(r.RatePlan.Campground.Name, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Rates> ordered = query.OrderBy(r => r.RatePlan.Campground.Name).ThenBy(r => r.RatePlan.Name).ThenBy(r => r.FromDate);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new RatePageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/CampRates/Index",
                RatePlans = _db.RatePlans.AsNoTracking().OrderBy(rp => rp.Name).ToList(),
                SiteTypes = _db.SiteTypes.AsNoTracking().OrderBy(st => st.Name).ToList()
            };
        }

        // POST: /CampRates/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Rates model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (model.RatePlanId <= 0)
            {
                ModelState.AddModelError(nameof(model.RatePlanId), "請選擇訂價方案");
            }
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError(nameof(model.FromDate), "起始日期需小於等於結束日期");
            }
            if (model.PricePerNight <= 0)
            {
                ModelState.AddModelError(nameof(model.PricePerNight), "每晚價格需大於 0");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.RateId = 0;
            _db.Rates.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RateTable", vm);
        }

        // POST: /CampRates/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Rates model)
        {
            if (model == null || model.RateId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Rates.FirstOrDefault(r => r.RateId == model.RateId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.RatePlanId <= 0)
            {
                ModelState.AddModelError(nameof(model.RatePlanId), "請選擇訂價方案");
            }
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError(nameof(model.FromDate), "起始日期需小於等於結束日期");
            }
            if (model.PricePerNight <= 0)
            {
                ModelState.AddModelError(nameof(model.PricePerNight), "每晚價格需大於 0");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.RatePlanId = model.RatePlanId;
            entity.SiteTypeId = model.SiteTypeId;
            entity.FromDate = model.FromDate;
            entity.ToDate = model.ToDate;
            entity.PricePerNight = model.PricePerNight;
            entity.MinNights = model.MinNights;
            entity.MaxNights = model.MaxNights;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RateTable", vm);
        }

        // POST: /CampRates/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int RateId)
        {
            if (RateId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Rates.FirstOrDefault(r => r.RateId == RateId);
            if (entity != null)
            {
                try
                {
                    _db.Rates.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RateTable", vm);
        }
    }
}
