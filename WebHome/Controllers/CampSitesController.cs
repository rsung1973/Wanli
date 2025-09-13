using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampSitesController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampSitesController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }

        // GET/POST: /CampSites
        [HttpGet, HttpPost]
        public IActionResult Index(string? q, int? campgroundId, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, campgroundId, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SiteTable", vm);
            }
            return View(vm);
        }

        private SitePageViewModel BuildPageViewModel(string? q, int? campgroundId, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Sites> query = _db.Sites.AsNoTracking()
                .Include(s => s.Campground)
                .Include(s => s.Area)
                .Include(s => s.SiteType);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(s => EF.Functions.Like(s.SiteNumber, $"%{keyword}%") || (s.Notes != null && EF.Functions.Like(s.Notes, $"%{keyword}%")));
            }
            if (campgroundId.HasValue && campgroundId.Value > 0)
            {
                query = query.Where(s => s.CampgroundId == campgroundId.Value);
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Sites> ordered = query.OrderByDescending(s => s.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();

            var vm = new SitePageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                Campgrounds = _db.Campgrounds.AsNoTracking().OrderBy(c => c.Name).ToList(),
                Areas = _db.Areas.AsNoTracking().OrderBy(a => a.Name).ToList(),
                SiteTypes = _db.SiteTypes.AsNoTracking().OrderBy(t => t.Name).ToList(),
                FetchUrl = Url.Action("Index", "CampSites"),
                CampgroundId = campgroundId
            };
            return vm;
        }

        // POST: /CampSites/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Sites model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.SiteNumber))
            {
                ModelState.AddModelError(nameof(model.SiteNumber), "營位號碼為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.SiteId = 0;
            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = null;
            _db.Sites.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, null, 1, 10);
            return PartialView("_SiteTable", vm);
        }

        // POST: /CampSites/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Sites model)
        {
            if (model == null || model.SiteId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Sites.FirstOrDefault(s => s.SiteId == model.SiteId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.SiteNumber))
            {
                ModelState.AddModelError(nameof(model.SiteNumber), "營位號碼為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.SiteNumber = model.SiteNumber.Trim();
            entity.CampgroundId = model.CampgroundId;
            entity.AreaId = model.AreaId;
            entity.SiteTypeId = model.SiteTypeId;
            entity.IsAccessible = model.IsAccessible;
            entity.HasElectricity = model.HasElectricity;
            entity.HasWater = model.HasWater;
            entity.MaxRvLength = model.MaxRvLength;
            entity.Notes = model.Notes;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, null, 1, 10);
            return PartialView("_SiteTable", vm);
        }

        // POST: /CampSites/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int SiteId)
        {
            if (SiteId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Sites.FirstOrDefault(s => s.SiteId == SiteId);
            if (entity != null)
            {
                try
                {
                    _db.Sites.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, null, 1, 10);
            return PartialView("_SiteTable", vm);
        }
    }
}
