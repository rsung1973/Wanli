using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class SiteBlocksController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public SiteBlocksController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /SiteBlocks
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SiteBlockTable", vm);
            }
            return View(vm);
        }

        private SiteBlockPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<SiteBlocks> query = _db.SiteBlocks.AsNoTracking().Include(b => b.Site).ThenInclude(s => s.Campground);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(b => EF.Functions.Like(b.Site.SiteNumber, $"%{keyword}%")
                                      || EF.Functions.Like(b.BlockType, $"%{keyword}%")
                                      || (b.Reason != null && EF.Functions.Like(b.Reason, $"%{keyword}%"))
                                      || (b.Site.Campground.Name != null && EF.Functions.Like(b.Site.Campground.Name, $"%{keyword}%"))
                                      );
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<SiteBlocks> ordered = query.OrderByDescending(b => b.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new SiteBlockPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/SiteBlocks/Index",
                Sites = _db.Sites.AsNoTracking().OrderBy(s => s.SiteNumber).ToList(),
                BlockTypeOptions = new[] { "Maintenance", "Reserved", "Closed" }
            };
        }

        // POST: /SiteBlocks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] SiteBlocks model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (model.SiteId <= 0)
            {
                ModelState.AddModelError(nameof(model.SiteId), "請選擇營位");
            }
            if (string.IsNullOrWhiteSpace(model.BlockType))
            {
                ModelState.AddModelError(nameof(model.BlockType), "請選擇封鎖類型");
            }
            if (model.StartDate > model.EndDate)
            {
                ModelState.AddModelError(nameof(model.StartDate), "起始日期需小於等於結束日期");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.SiteBlockId = 0;
            model.CreatedAt = DateTime.UtcNow;
            _db.SiteBlocks.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteBlockTable", vm);
        }

        // POST: /SiteBlocks/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] SiteBlocks model)
        {
            if (model == null || model.SiteBlockId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteBlocks.FirstOrDefault(b => b.SiteBlockId == model.SiteBlockId);
            if (entity == null)
            {
                return NotFound();
            }
            if (model.SiteId <= 0)
            {
                ModelState.AddModelError(nameof(model.SiteId), "請選擇營位");
            }
            if (string.IsNullOrWhiteSpace(model.BlockType))
            {
                ModelState.AddModelError(nameof(model.BlockType), "請選擇封鎖類型");
            }
            if (model.StartDate > model.EndDate)
            {
                ModelState.AddModelError(nameof(model.StartDate), "起始日期需小於等於結束日期");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.SiteId = model.SiteId;
            entity.BlockType = model.BlockType;
            entity.StartDate = model.StartDate;
            entity.EndDate = model.EndDate;
            entity.Reason = model.Reason;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteBlockTable", vm);
        }

        // POST: /SiteBlocks/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long SiteBlockId)
        {
            if (SiteBlockId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteBlocks.FirstOrDefault(b => b.SiteBlockId == SiteBlockId);
            if (entity != null)
            {
                try
                {
                    _db.SiteBlocks.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteBlockTable", vm);
        }
    }
}
