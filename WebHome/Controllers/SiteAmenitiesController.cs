using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class SiteAmenitiesController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public SiteAmenitiesController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /SiteAmenities
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SiteAmenityTable", vm);
            }
            return View(vm);
        }

        private SiteAmenityPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<SiteAmenities> query = _db.SiteAmenities.AsNoTracking()
                .Include(sa => sa.Site).ThenInclude(s => s.Campground)
                .Include(sa => sa.Amenity);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(sa => EF.Functions.Like(sa.Site.SiteNumber, $"%{keyword}%")
                                        || (sa.Site.Campground.Name != null && EF.Functions.Like(sa.Site.Campground.Name, $"%{keyword}%"))
                                        || EF.Functions.Like(sa.Amenity.Name, $"%{keyword}%")
                                        || (sa.Amenity.Code != null && EF.Functions.Like(sa.Amenity.Code, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<SiteAmenities> ordered = query.OrderBy(sa => sa.Site.Campground.Name).ThenBy(sa => sa.Site.SiteNumber).ThenBy(sa => sa.Amenity.Name);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new SiteAmenityPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/SiteAmenities/Index",
                Sites = _db.Sites.AsNoTracking().OrderBy(s => s.SiteNumber).ToList(),
                Amenities = _db.Amenities.AsNoTracking().OrderBy(a => a.Name).ToList()
            };
        }

        // POST: /SiteAmenities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] SiteAmenities model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (model.SiteId <= 0)
            {
                ModelState.AddModelError(nameof(model.SiteId), "請選擇營位");
            }
            if (model.AmenityId <= 0)
            {
                ModelState.AddModelError(nameof(model.AmenityId), "請選擇設施");
            }
            bool exists = _db.SiteAmenities.Any(sa => sa.SiteId == model.SiteId && sa.AmenityId == model.AmenityId);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "此營位已具備該設施");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.SiteAmenityId = 0;
            _db.SiteAmenities.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteAmenityTable", vm);
        }

        // POST: /SiteAmenities/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] SiteAmenities model)
        {
            if (model == null || model.SiteAmenityId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteAmenities.FirstOrDefault(sa => sa.SiteAmenityId == model.SiteAmenityId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.SiteId <= 0)
            {
                ModelState.AddModelError(nameof(model.SiteId), "請選擇營位");
            }
            if (model.AmenityId <= 0)
            {
                ModelState.AddModelError(nameof(model.AmenityId), "請選擇設施");
            }
            bool duplicate = _db.SiteAmenities.Any(sa => sa.SiteAmenityId != model.SiteAmenityId && sa.SiteId == model.SiteId && sa.AmenityId == model.AmenityId);
            if (duplicate)
            {
                ModelState.AddModelError(string.Empty, "此營位已具備該設施");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.SiteId = model.SiteId;
            entity.AmenityId = model.AmenityId;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteAmenityTable", vm);
        }

        // POST: /SiteAmenities/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int SiteAmenityId)
        {
            if (SiteAmenityId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteAmenities.FirstOrDefault(sa => sa.SiteAmenityId == SiteAmenityId);
            if (entity != null)
            {
                try
                {
                    _db.SiteAmenities.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteAmenityTable", vm);
        }
    }
}
