using System.Data.Entity;
using Monitoring.DAL.Entities;
using Monitoring.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace Monitoring.DAL.Repositories.Impl
{
    public class MonthlySummaryRepository
        : BaseRepository<MonthlySummary>, IMonthlySummaryRepository
    {
        public MonthlySummaryRepository(DbContext context) : base(context) { }
    }
}

