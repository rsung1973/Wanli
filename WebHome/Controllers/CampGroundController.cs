using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampGroundController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampGroundController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }

        // GET: /CampGround
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_CampgroundTable", vm);
            }
            return View(vm);
        }

        private CampgroundPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Campgrounds> query = _db.Campgrounds.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(c => EF.Functions.Like(c.Name, $"%{keyword}%") || (c.Address != null && EF.Functions.Like(c.Address, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Campgrounds> ordered = query.OrderByDescending(c => c.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new CampgroundPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q
            };
        }

        // POST: /CampGround/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Campgrounds model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.CampgroundId = 0;
            model.CreatedAt = DateTime.UtcNow;
            model.UpdatedAt = null;
            _db.Campgrounds.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CampgroundTable", vm);
        }

        // POST: /CampGround/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Campgrounds model)
        {
            if (model == null || model.CampgroundId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Campgrounds.FirstOrDefault(c => c.CampgroundId == model.CampgroundId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.Name = model.Name.Trim();
            entity.Address = model.Address;
            entity.TimeZone = model.TimeZone;
            entity.Description = model.Description;
            entity.UpdatedAt = DateTime.UtcNow;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CampgroundTable", vm);
        }

        // POST: /CampGround/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int CampgroundId)
        {
            if (CampgroundId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Campgrounds.FirstOrDefault(c => c.CampgroundId == CampgroundId);
            if (entity != null)
            {
                try
                {
                    _db.Campgrounds.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_CampgroundTable", vm);
        }
    }
}
