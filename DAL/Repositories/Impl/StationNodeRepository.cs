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
    public class StationNodeRepository
        : BaseRepository<StationNode>, IStationNodeRepository
    {
        public StationNodeRepository(DbContext context) : base(context) { }
    }
}
