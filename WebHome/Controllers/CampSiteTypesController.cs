using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampSiteTypesController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampSiteTypesController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }

        // GET: /CampSiteTypes
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_SiteTypeTable", vm);
            }
            return View(vm);
        }

        private SiteTypePageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<SiteTypes> query = _db.SiteTypes.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(t => EF.Functions.Like(t.Code, $"%{keyword}%")
                                       || EF.Functions.Like(t.Name, $"%{keyword}%")
                                       || (t.Description != null && EF.Functions.Like(t.Description, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<SiteTypes> ordered = query.OrderBy(t => t.Name);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new SiteTypePageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/CampSiteTypes/Index"
            };
        }

        // POST: /CampSiteTypes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] SiteTypes model)
        {
            if (model == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrWhiteSpace(model.Code))
            {
                ModelState.AddModelError(nameof(model.Code), "代碼為必填");
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            model.SiteTypeId = 0;
            model.Code = model.Code.Trim();
            model.Name = model.Name.Trim();
            _db.SiteTypes.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteTypeTable", vm);
        }

        // POST: /CampSiteTypes/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] SiteTypes model)
        {
            if (model == null || model.SiteTypeId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteTypes.FirstOrDefault(t => t.SiteTypeId == model.SiteTypeId);
            if (entity == null)
            {
                return NotFound();
            }
            if (string.IsNullOrWhiteSpace(model.Code))
            {
                ModelState.AddModelError(nameof(model.Code), "代碼為必填");
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                ModelState.AddModelError(nameof(model.Name), "名稱為必填");
            }
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            entity.Code = model.Code.Trim();
            entity.Name = model.Name.Trim();
            entity.MaxOccupancy = model.MaxOccupancy;
            entity.Description = model.Description;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteTypeTable", vm);
        }

        // POST: /CampSiteTypes/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int SiteTypeId)
        {
            if (SiteTypeId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.SiteTypes.FirstOrDefault(t => t.SiteTypeId == SiteTypeId);
            if (entity != null)
            {
                try
                {
                    _db.SiteTypes.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_SiteTypeTable", vm);
        }
    }
}
