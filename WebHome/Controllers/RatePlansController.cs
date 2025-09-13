using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class RatePlansController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public RatePlansController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }

        // GET: /RatePlans
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_RatePlanTable", vm);
            }
            return View(vm);
        }

        private RatePlanPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<RatePlans> query = _db.RatePlans.AsNoTracking().Include(r => r.Campground);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(r => EF.Functions.Like(r.Name, $"%{keyword}%")
                                      || (r.Description != null && EF.Functions.Like(r.Description, $"%{keyword}%"))
                                      || (r.Campground.Name != null && EF.Functions.Like(r.Campground.Name, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<RatePlans> ordered = query.OrderBy(r => r.Campground.Name).ThenBy(r => r.RatePlanId);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new RatePlanPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/RatePlans/Index",
                Campgrounds = _db.Campgrounds.AsNoTracking().OrderBy(c => c.Name).ToList()
            };
        }

        // POST: /RatePlans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] RatePlans model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.RatePlanId = 0;
            model.Name = model.Name.Trim();
            model.CreatedAt = DateTime.UtcNow;
            _db.RatePlans.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RatePlanTable", vm);
        }

        // POST: /RatePlans/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] RatePlans model)
        {
            if (model == null || model.RatePlanId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.RatePlans.FirstOrDefault(r => r.RatePlanId == model.RatePlanId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.Name = model.Name.Trim();
            entity.CampgroundId = model.CampgroundId;
            entity.Description = model.Description;
            entity.IsActive = model.IsActive;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RatePlanTable", vm);
        }

        // POST: /RatePlans/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int RatePlanId)
        {
            if (RatePlanId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.RatePlans.FirstOrDefault(r => r.RatePlanId == RatePlanId);
            if (entity != null)
            {
                try
                {
                    _db.RatePlans.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_RatePlanTable", vm);
        }
    }
}
