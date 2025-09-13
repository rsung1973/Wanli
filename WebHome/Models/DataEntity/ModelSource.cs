using CommonLib.Core.DataWork;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebHome.Models.DataEntity
{
    public class ModelSource : GenericManager<ApplicationDbContext>
    {
        public ModelSource() : base() { }
        public ModelSource(GenericManager<ApplicationDbContext> manager) : base(manager) { }

    }

}
