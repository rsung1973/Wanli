using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebHome.Models.DataEntity;
using WebHome.Models.ViewModel;

namespace WebHome.Controllers
{
    public class CampAmenitiesController : SampleController
    {
        private readonly ApplicationDbContext _db;

        public CampAmenitiesController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory, ApplicationDbContext db) : base(serviceProvider, loggerFactory)
        {
            _db = db;
        }

        // GET: /CampAmenities
        public IActionResult Index(string? q, int page = 1, int pageSize = 10)
        {
            var vm = BuildPageViewModel(q, page, pageSize);
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_AmenityTable", vm);
            }
            return View(vm);
        }

        private AmenityPageViewModel BuildPageViewModel(string? q, int page, int pageSize)
        {
            if (pageSize <= 0) pageSize = -1; // all
            if (page <= 0) page = 1;
            IQueryable<Amenities> query = _db.Amenities.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(q))
            {
                var keyword = q.Trim();
                query = query.Where(a => (a.Code != null && EF.Functions.Like(a.Code, $"%{keyword}%"))
                                     || EF.Functions.Like(a.Name, $"%{keyword}%")
                                     || (a.Description != null && EF.Functions.Like(a.Description, $"%{keyword}%")));
            }
            var totalCount = query.Count();
            int totalPages = pageSize > 0 ? (int)Math.Ceiling(totalCount / (double)pageSize) : 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            IQueryable<Amenities> ordered = query.OrderBy(a => a.Name);
            if (pageSize > 0)
            {
                ordered = ordered.Skip((page - 1) * pageSize).Take(pageSize);
            }
            var items = ordered.ToList();
            return new AmenityPageViewModel
            {
                Items = items,
                PageIndex = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Q = q,
                FetchUrl = "/CampAmenities/Index"
            };
        }

        // POST: /CampAmenities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromForm] Amenities model)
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
            model.AmenityId = 0;
            model.Name = model.Name.Trim();
            if (!string.IsNullOrWhiteSpace(model.Code)) model.Code = model.Code.Trim();
            _db.Amenities.Add(model);
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AmenityTable", vm);
        }

        // POST: /CampAmenities/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Update([FromForm] Amenities model)
        {
            if (model == null || model.AmenityId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Amenities.FirstOrDefault(a => a.AmenityId == model.AmenityId);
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
            entity.Code = string.IsNullOrWhiteSpace(model.Code) ? null : model.Code.Trim();
            entity.Description = model.Description;
            _db.SaveChanges();
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AmenityTable", vm);
        }

        // POST: /CampAmenities/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int AmenityId)
        {
            if (AmenityId <= 0)
            {
                return BadRequest();
            }
            var entity = _db.Amenities.FirstOrDefault(a => a.AmenityId == AmenityId);
            if (entity != null)
            {
                try
                {
                    _db.Amenities.Remove(entity);
                    _db.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    // ignore or log
                }
            }
            var vm = BuildPageViewModel(null, 1, 10);
            return PartialView("_AmenityTable", vm);
        }
    }
}
