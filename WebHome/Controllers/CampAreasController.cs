using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampAreasController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampAreasController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }
        // GET: /CampAreas
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_AreaTable", vm);
            }
            return View(vm);
        }

        private AreaPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Areas> query = _db.Areas.AsNoTracking().Include(a => a.Campground);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(a => EF.Functions.Like(a.Name, $"%{keyword}%")
                                      || (a.Description != null && EF.Functions.Like(a.Description, $"%{keyword}%"))
                                      || (a.Campground.Name != null && EF.Functions.Like(a.Campground.Name, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Areas> ordered = query.OrderBy(a => a.Campground.Name).ThenBy(a => a.SortOrder).ThenBy(a => a.AreaId);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            var vm = new AreaPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/CampAreas/Index",
                Campgrounds = _db.Campgrounds.AsNoTracking().OrderBy(c => c.Name).ToList()
            };
            return vm;
        }

        // POST: /CampAreas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Areas model)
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
            model.AreaId = 0;
            model.Name = model.Name.Trim();
            _db.Areas.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AreaTable", vm);
        }

        // POST: /CampAreas/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Areas model)
        {
            if (model == null || model.AreaId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Areas.FirstOrDefault(a => a.AreaId == model.AreaId);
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
            entity.SortOrder = model.SortOrder;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AreaTable", vm);
        }

        // POST: /CampAreas/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int AreaId)
        {
            if (AreaId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Areas.FirstOrDefault(a => a.AreaId == AreaId);
            if (entity != null)
            {
                try
                {
                    _db.Areas.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AreaTable", vm);
        }
    }
}
