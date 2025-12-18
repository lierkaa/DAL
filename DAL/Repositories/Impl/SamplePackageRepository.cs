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
    public class SamplePackageRepository
        : BaseRepository<SamplePackage>, ISamplePackageRepository
    {
        public SamplePackageRepository(DbContext context) : base(context) { }
    }
}

