using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class MaintenanceRequestsController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public MaintenanceRequestsController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /MaintenanceRequests
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_MaintenanceRequestTable", vm);
            }
            return View(vm);
        }

        private MaintenanceRequestPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<MaintenanceRequests> query = _db.MaintenanceRequests.AsNoTracking()
                .Include(r => r.Campground)
                .Include(r => r.Site);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(r => EF.Functions.Like(r.Title, $"%{keyword}%")
                                      || (r.Description != null && EF.Functions.Like(r.Description, $"%{keyword}%"))
                                      || (r.Campground.Name != null && EF.Functions.Like(r.Campground.Name, $"%{keyword}%"))
                                      || (r.Site != null && EF.Functions.Like(r.Site.SiteNumber, $"%{keyword}%"))
                                      || EF.Functions.Like(r.Status, $"%{keyword}%"));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<MaintenanceRequests> ordered = query.OrderByDescending(r => r.CreatedAt);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new MaintenanceRequestPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/MaintenanceRequests/Index",
                Campgrounds = _db.Campgrounds.AsNoTracking().OrderBy(c => c.Name).ToList(),
                Sites = _db.Sites.AsNoTracking().OrderBy(s => s.SiteNumber).ToList(),
                StatusOptions = new[] { "Open", "InProgress", "Resolved", "Closed" }
            };
        }

        // POST: /MaintenanceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] MaintenanceRequests model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "標題為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (string.IsNullOrWhiteSpace(model.Status))
            {
                model.Status = "Open";
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.RequestId = 0;
            model.Title = model.Title.Trim();
            model.CreatedAt = DateTime.UtcNow;
            _db.MaintenanceRequests.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_MaintenanceRequestTable", vm);
        }

        // POST: /MaintenanceRequests/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] MaintenanceRequests model)
        {
            if (model == null || model.RequestId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.MaintenanceRequests.FirstOrDefault(r => r.RequestId == model.RequestId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                ModelState.AddModelError(nameof(model.Title), "標題為必填");
            }
            if (model.CampgroundId <= 0)
            {
                ModelState.AddModelError(nameof(model.CampgroundId), "請選擇露營區");
            }
            if (string.IsNullOrWhiteSpace(model.Status))
            {
                ModelState.AddModelError(nameof(model.Status), "請選擇狀態");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.Title = model.Title.Trim();
            entity.Description = model.Description;
            entity.CampgroundId = model.CampgroundId;
            entity.SiteId = model.SiteId;
            entity.Status = model.Status;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_MaintenanceRequestTable", vm);
        }

        // POST: /MaintenanceRequests/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long RequestId)
        {
            if (RequestId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.MaintenanceRequests.FirstOrDefault(r => r.RequestId == RequestId);
            if (entity != null)
            {
                try
                {
                    _db.MaintenanceRequests.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_MaintenanceRequestTable", vm);
        }
    }
}
