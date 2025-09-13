using CommonLib.DataAccess;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebHome.Properties;

namespace WebHome.Models.DataEntity
{
    public partial class ApplicationDbContext
    {
        private SqlLogger? _logWriter;
        public ApplicationDbContext()
        {
            if(CommonLib.Core.Properties.AppSettings.Default.SqlLog)
            {
                _logWriter = new SqlLogger { IgnoreSelect = CommonLib.Core.Properties.AppSettings.Default.SqlLogIgnoreSelect };
            }
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlServer(AppSettings.Default.ConnectionString)
                    .LogTo((sql) => 
                    {
                        _logWriter?.WriteLine(sql);
                    });

        public override void Dispose()
        {
            base.Dispose();
            _logWriter?.Dispose();
        }

    }
}
