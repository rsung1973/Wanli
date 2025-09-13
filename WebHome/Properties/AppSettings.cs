using CommonLib.Utility.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace WebHome.Properties
{
    public partial class AppSettings : AppSettingsBase
    {
        static AppSettings()
        {
            _default = Initialize<AppSettings>(typeof(AppSettings).Namespace);
        }

        public AppSettings() : base()
        {

        }

        static AppSettings _default;
        public static AppSettings Default => _default;

        public static void Reload()
        {
            Reload<AppSettings>(ref _default, typeof(AppSettings).Namespace);
        }

        public String SystemKeyName { get; set; } = "SystemKey.new.json";
        public String? ConnectionString { get; set; } = "TrustServerCertificate=True;Password=eivoeivo;Persist Security Info=True;User ID=eivo;Initial Catalog=WanliCamp;Data Source=vm-titan\\sqlexpress,1433";
        public int PageSize { get; set; } = 10;
        public long TimeoutTicks { get; set; } = 86400000000000;
        public string[] AllowCORS { get; set; } = { "https://localhost:7224","http://localhost:5180" };

    }
}
