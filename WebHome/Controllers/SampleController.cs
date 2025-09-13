using CommonLib.Core.DataWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Globalization;
using WebHome.Models.DataEntity;

namespace WebHome.Controllers
{
    public class SampleController : CommonLib.Core.Controllers.SampleController
    {
        // GET: Sample
        protected internal ModelSource? _dataSource;

        protected internal bool _dbInstance;
        protected internal GenericManager<ApplicationDbContext>? models;

        public SampleController(IServiceProvider serviceProvider, ILoggerFactory loggerFactory) : base(serviceProvider)
        {
            Logger = loggerFactory.CreateLogger(this.GetType());
        }

        public ILogger Logger
        {
            get;
            private set;
        }

        public ModelSource DataSource => _dataSource!;

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            models = HttpContext.Items["__DB_Instance"] as GenericManager<ApplicationDbContext>;
            if (models == null)
            {
                models = new GenericManager<ApplicationDbContext>();
                _dbInstance = true;
                HttpContext.Items["__DB_Instance"] = models;
            }

            _dataSource = new ModelSource(models);
            HttpContext.Items["Models"] = DataSource;
            HttpContext.Items["Controller"] = this;

            var lang = Request.Cookies["cLang"];
            if (lang != null)
            {
                var cultureInfo = new CultureInfo(lang);
                Thread.CurrentThread.CurrentUICulture = cultureInfo;
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(cultureInfo.Name);
                ViewBag.Lang = lang;
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (_dbInstance)
            {
                models!.Dispose();
            }
        }

        //public int DecryptKeyValue(QueryViewModel viewModel, out bool expired)
        //{
        //    int keyID = viewModel.DecryptKeyValue(out long ticks);
        //    expired = (DateTime.Now.Ticks - ticks) > Settings.Default.TimeoutTicks;
        //    return keyID;
        //}

    }

}
